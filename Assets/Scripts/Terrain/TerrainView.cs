using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Serialization;

// Do this so cached chunk can be linked with buffered chunk data (Why am I doing this ?)
public class ChunkCache
{
  public Chunk chunk;
  public ChunkData chunkBufferedData;
}

public class TerrainView : MonoBehaviour
{
  [Header("Default Chunk Data")]
  [SerializeField] private Chunk chunkPrefab;
  [SerializeField] private int chunkWidth = 5; 
  [SerializeField] private int chunkHeight = 3; 
  public int chunkLoopMultiplier = 15; // NOTE: Max would be 8325 before reaching float point imprecision

  [Header("Removal")]
  public bool removeChunks = true;
  public int removalDestinationIndex = -15;
  public int removalHeightLoopMultiplier = 0;
  public int removalCheckPointHeightLoopMultiplier = 0;
  public int removalPositionUpdateIgnorance = 5;
  public int deleteThreshold = 3;
  public int2 removalChunkIndex;
  public int2 removalAbsoluteChunkIndex;

  [Header("Player")]
  public int heightLoopMultiplier = 0;
  public int2 playerChunkIndex;
  public int2 playerAbsoluteChunkIndex;
  
  [Header("Miscs")]
  public bool loop = true;
  public int saveZonePerChunks = 20;
  public int nextCheckPointIndex;
  public int prevCheckPointIndex = 0;
  public float customChunkChance = 0.02f;

  public GameObject home;
  public GameObject homeWall;
  public Shredder removalShredder;
  public Shredder removalShredderClone;
  public List<ChunkData> chunksBuffer = new List<ChunkData>();
  // Default to caching 3x3 chunks
  public ChunkCache[] chunksCache = new ChunkCache[9];
  public Dictionary<ObjectType, ChunkObjectsPool> chunkObjectsPools = new();
  
  public Action<int2> onAbsoluteIndicesChange;

  [Header("Debugging")]
  public GameObject checkPointObj;
  public GameObject playerCheckPoint;

  private float chunkRectWidth;
  private float chunkRectHeight;
  private int2 prevRemovalChunkIndex;
  private int2 prevPlayerChunkIndex = new (0, -1);
  private int2 prevAbsolutePlayerChunkIndex = new (0, -1);
  private Dictionary<string, Chunk> chunks = new Dictionary<string, Chunk>();
  private Player player;
  private Vector2 playerPos;
  private Transform playerTransform;
  private Transform removalTransform;
  private Transform removalTransformClone;
  private ChunkObjectsManagerScriptable objectsManager;
  private ChallengeManager challengeManager;
  private GameManager gameManager;
  private int maxLoopHeight;

  // Singleton
  private static TerrainView instance;
  public static TerrainView Instance
  {
    get
    {
      if (instance == null)
      {
        instance = FindAnyObjectByType<TerrainView>();

        if (instance == null)
        {
          GameObject go = new GameObject(typeof(TerrainView).Name);
          instance = go.AddComponent<TerrainView>();
        }
      }
      return instance;
    }
  }

  private void Awake()
  {
    gameManager = GameManager.Instance;

    objectsManager = gameManager.chunkObjectsManager;

    // Initialize pools of chunk objects
    foreach (var item in objectsManager.items)
    {
      if (chunkObjectsPools.ContainsKey(item.objectType)) continue;

      ChunkObjectsPool chunkObjectsPool = new(item.prefab);
      chunkObjectsPools.Add(item.objectType, chunkObjectsPool);
    }
  }


  void Start()
  {
    player = Player.GetPlayers()[0];

    challengeManager = ChallengeManager.Instance;

    chunkRectWidth = chunkPrefab.rectTransform.rect.width;
    chunkRectHeight = chunkPrefab.rectTransform.rect.height;

    maxLoopHeight = chunkLoopMultiplier * chunkPrefab.chunkHeight;

    playerTransform = player.transform;
    playerPos = playerTransform.position;
    removalTransform = removalShredder.transform;
    removalTransformClone = removalShredderClone.transform;

    removalChunkIndex = GetRemovalPositionChunkIndices(removalTransform.position);
    prevRemovalChunkIndex = removalChunkIndex;

    // chunksCache = new ChunkCache[(int)Mathf.Pow(chunkSize , 2)];
    chunksCache = new ChunkCache[chunkWidth * chunkHeight];

    homeWall.SetActive(false);
  }

  void Update()
  {
    UpdateSafeCheck();
    UpdateTerrainLoop();
    UpdateScenery(); 
    UpdateRemovalPosition();
    UpdateChunkRemoval();
    UpdateOnPlayerChunkIndicesChange();
    UpdateVariables();
  }

  public int2 GetPositionChunkIndices(Vector2 pos)
  {
    int chunkIndexX = (int)Math.Floor(pos.x / chunkRectWidth);
    int chunkIndexY = (int)Math.Floor(pos.y / chunkRectHeight);

    if (!loop) return new() { x = chunkIndexX, y = chunkIndexY };

    // return new() { x = chunkIndexX, y = (chunkIndexY % chunkLoopMultiplier + chunkLoopMultiplier) % chunkLoopMultiplier };
    return new() { x = chunkIndexX, y = chunkIndexY % chunkLoopMultiplier };

  }

  public int2 GetRemovalPositionChunkIndices(Vector2 pos)
  {
    int chunkIndexX = (int)Math.Floor(pos.x / chunkRectWidth);
    int chunkIndexY = (int)Math.Floor(pos.y / chunkRectHeight);

    if (!loop) return new() { x = chunkIndexX, y = chunkIndexY };

    return new() { x = chunkIndexX, y = chunkIndexY % chunkLoopMultiplier };
  }

  public int2 GetActualPositionChunkIndices(int2 posRelative)
  {
    return new() { x = posRelative.x, y = posRelative.y + chunkLoopMultiplier * heightLoopMultiplier };
  }

  public int2 GetRemovalActualPositionChunkIndices(int2 posRelative)
  {
    return new() { x = posRelative.x, y = posRelative.y + chunkLoopMultiplier * removalHeightLoopMultiplier };
  }

  public Dictionary<string, Chunk> GetChunks()
  {
    return chunks;
  }

  public int[] GetChunkIndices(string id)
  {
    string[] indices = id.Split('_');
    return new int[] { int.Parse(indices[0]), int.Parse(indices[1]) };
  }

  public void RemoveChunk(string id)
  {
    Chunk chunk = chunks[id];
    chunks.Remove(id);
    Destroy(chunk.gameObject);
  }

  public ChunkCache FindCacheChunk(int x, int y, ChunkCache[] cache)
  {
    foreach (ChunkCache chunkCache in cache)
    {
      if (chunkCache == null) continue;
      if (chunkCache.chunk.x == x && chunkCache.chunk.y == y)
      {
        return chunkCache;
      }
    }

    return null;
  }

  public ChunkData FindBufferChunk(int x, int y, List<ChunkData> buffer)
  {
    foreach (ChunkData chunk in buffer)
    {
      if (chunk.x == x && chunk.y == y)
      {
        return chunk;
      }
    }

    return null;
  }

  public void Reset()
  {
    foreach (var chunkData in chunksCache)
    {
      Destroy(chunkData.chunk.gameObject);
    }

    chunksBuffer = new List<ChunkData>();
    chunksCache = new ChunkCache[9];
    
    // Revert removal destination
    removalDestinationIndex = -1;
    removalShredder.RemoveDestination();
    
    // Reseting checkpoints
    nextCheckPointIndex = saveZonePerChunks;
    prevCheckPointIndex = 0;

    // Reset height multiplier for looping terrain
    heightLoopMultiplier = 0;
    removalHeightLoopMultiplier = 0;

    if (playerChunkIndex.y == 0 && playerChunkIndex.x == 0)
    {
      GenerateChunkWithMuliplier(chunkWidth, chunkHeight, int2.zero);
    }

    // Assuming chunk will be completely genereted within 0.1s before removing wall
    StartCoroutine(DelayedAction(0.1f, () => homeWall.SetActive(false)));
  }

  private void UpdateVariables()
  {
    playerPos = playerTransform.position;

    prevRemovalChunkIndex = removalChunkIndex;
    prevPlayerChunkIndex = playerChunkIndex;
    prevAbsolutePlayerChunkIndex = playerAbsoluteChunkIndex;

    removalChunkIndex = GetRemovalPositionChunkIndices(removalTransform.position);
    removalAbsoluteChunkIndex = GetRemovalActualPositionChunkIndices(removalChunkIndex);    
    playerChunkIndex = GetPositionChunkIndices(playerPos);
    playerAbsoluteChunkIndex = GetActualPositionChunkIndices(playerChunkIndex);
  }

  // For audio sources optimization
  private void UpdateSoundSource()
  {
    for (int i = 0; i < chunksCache.Length; i++)
    {
      ChunkCache chunkCache = chunksCache[i];
      Chunk chunk = chunkCache.chunk;

      if (
        chunk.x <= playerAbsoluteChunkIndex.x + 1 && 
        chunk.x >= playerAbsoluteChunkIndex.x - 1 &&
        chunk.y <= playerAbsoluteChunkIndex.y + 1 && 
        chunk.y >= playerAbsoluteChunkIndex.y - 1 
      )
      {
        chunk.chunkObjects.ForEach((obj) => obj.EnableSound());
      }
      else
      {
        chunk.chunkObjects.ForEach((obj) => obj.DisableSound());        
      }
    }
  }

  private void UpdateScenery()
  {
    if (heightLoopMultiplier == 0 && playerAbsoluteChunkIndex.y < 6)
    {
      home.SetActive(true);
    }
    else
    {
      home.SetActive(false);
    }
  }


  // NOTE: call this fucking sparingly
  private void UpdateTerrainLoop()
  {
    if (!loop) return;

    if (removalTransform.position.y >= maxLoopHeight)
    {
      float newY = Mathf.Max(0, removalTransform.position.y - maxLoopHeight);
      Vector2 pos = new Vector2(playerTransform.position.x, newY + 0.2f);

      removalTransform.position = pos;

      removalHeightLoopMultiplier += 1;

      // Update index based on height multiplier
      removalChunkIndex = GetRemovalPositionChunkIndices(removalTransform.position);
      removalAbsoluteChunkIndex = GetRemovalActualPositionChunkIndices(removalChunkIndex);

      // When removal is moved back to beginning
      Debug.Log("Removal: Position loop reset check ");
      Debug.Log("Removal: Set removal destination and begin moving");

      SetRemovalPosition(ignoreCurrentDestionation: true);

      if (heightLoopMultiplier > removalHeightLoopMultiplier)
      {
        removalShredderClone.gameObject.SetActive(true);
      }
      else
      {
        removalShredderClone.gameObject.SetActive(false);
      }
    }

    if (playerPos.y >= maxLoopHeight)
    {
      float newY = Mathf.Max(0, playerTransform.position.y - maxLoopHeight);

      Vector2 pos = new Vector2(playerTransform.position.x, newY + 0.2f);

      heightLoopMultiplier += 1;

      playerTransform.position = pos; 
      playerPos = pos;
      
      // Update index based on height multiplier
      playerChunkIndex = GetPositionChunkIndices(playerPos);
      playerAbsoluteChunkIndex = GetActualPositionChunkIndices(playerChunkIndex);

      if (heightLoopMultiplier > removalHeightLoopMultiplier)
      {
        removalShredderClone.gameObject.SetActive(true);
      }
      else
      {
        removalShredderClone.gameObject.SetActive(false);
      }

      GenerateChunkWithMuliplier(chunkWidth, chunkHeight, playerChunkIndex, moveChunk: true);

      return;
    }

    if (playerPos.y < 0 && playerAbsoluteChunkIndex.y > 0)
    {    
      float newY = Mathf.Max(maxLoopHeight, playerTransform.position.y + maxLoopHeight);

      Vector2 pos = new Vector2(playerTransform.position.x, newY - 0.2f);

      int nextMultipiler = Math.Max(heightLoopMultiplier - 1, -1);
      
      heightLoopMultiplier = nextMultipiler;


      playerTransform.position = pos; 
      playerPos = pos;

      // Update index based on height multiplier
      playerChunkIndex = GetPositionChunkIndices(playerPos);
      playerAbsoluteChunkIndex = GetActualPositionChunkIndices(playerChunkIndex);
      
      if (heightLoopMultiplier > removalHeightLoopMultiplier)
      {
        removalShredderClone.gameObject.SetActive(true);
      }
      else
      {
        removalShredderClone.gameObject.SetActive(false);
      }

      GenerateChunkWithMuliplier(chunkWidth, chunkHeight, playerChunkIndex, moveChunk: true);

      return;
    }
  }

  // NOTE: I think we should move this somewhere else :skull:
  private void UpdateShredderProperties()
  {
    ShredderDifficulty shredderDifficulty = gameManager.GetShredderDifficulty();

    removalShredder.speed = shredderDifficulty.speed;
  }

  private void UpdateSafeCheck()
  {
    // Handle case where player below removal
    if (playerAbsoluteChunkIndex.y < removalAbsoluteChunkIndex.y)
    {
      playerTransform.position = (Vector2)removalTransform.position + new Vector2(0, 1f);
    }
    
    // Always ensure player height loop multipier greater than that of removal
    if (heightLoopMultiplier < removalHeightLoopMultiplier)
    {
      heightLoopMultiplier = removalHeightLoopMultiplier;
    }
  }

  private void UpdateRemovalPosition()
  { 
    if (!gameManager.gameStart) return;

    // Handle case where removal not visible after player teleported to the beginning of the loop
    if (removalShredderClone.gameObject.activeSelf)
    {      
      removalTransformClone.position = new Vector2(
        removalTransform.position.x, 
        removalTransform.position.y - maxLoopHeight
      );
    }

    // Update check point
    if (playerAbsoluteChunkIndex.y >= nextCheckPointIndex) {
      prevCheckPointIndex = nextCheckPointIndex;
      nextCheckPointIndex += saveZonePerChunks;

      // Assure removal is below save zone 
      removalDestinationIndex = prevCheckPointIndex - 1;
      removalShredder.RemoveDestination();

      SetRemovalPosition();
    }
  }

  private void SetRemovalPosition(bool ignoreCurrentDestionation = false)
  {
    // Debug
    // playerCheckPoint.transform.position = new Vector2(0, removalDestinationIndex * chunkRectHeight % chunkLoopMultiplier);    
    // Debug.Log(removalAbsoluteChunkIndex.y >= removalDestinationIndex ? "true" : "false");
    // Debug.Log(removalShredder.destination);
    // Debug.Log(playerAbsoluteChunkIndex.y - removalAbsoluteChunkIndex.y);

    // Handling movement
    // If player can still see removal, not update its position
    if (removalShredder.destination != null && !ignoreCurrentDestionation) return;
    if (removalAbsoluteChunkIndex.y >= removalDestinationIndex) return;
    if (playerAbsoluteChunkIndex.y - removalAbsoluteChunkIndex.y < removalPositionUpdateIgnorance) return;
    
    Debug.Log("Removal: Set removal destination and begin moving");

    float y = removalShredder.transform.position.y;
    float dy = (removalDestinationIndex - removalAbsoluteChunkIndex.y) * chunkRectHeight;
    float r = y - removalChunkIndex.y * chunkRectHeight;
    
    float newY = removalShredder.transform.position.y + dy - r;

    // Debug
    // checkPointObj.transform.position = new Vector2(0, newY);

    removalShredder.SetDestination(new Vector2(0, newY), () =>
    {
      Debug.Log("Removal: Destination reached");
    });
  }

  private void UpdateChunks()
  {
    GenerateChunkWithMuliplier(chunkWidth, chunkHeight, playerChunkIndex);
    return;
  }

  private IEnumerator ChangeHeightLoopMultiplier(int value)
  {
    float elapsedTime = 0f;
    while (elapsedTime < 1f)
    {
      elapsedTime += Time.deltaTime;

      yield return null;
    }

    heightLoopMultiplier += value;
  }

  private void UpdateOnPlayerChunkIndicesChange()
  {
    if (playerChunkIndex.x != prevPlayerChunkIndex.x || playerChunkIndex.y != prevPlayerChunkIndex.y)
    {
      UpdateChunks();
      UpdateShredderProperties();
      UpdateSoundSource();

      onAbsoluteIndicesChange?.Invoke(playerAbsoluteChunkIndex);
    }
  }

  private void UpdateChunkRemoval()
  {
    if (!removeChunks) return;
    if (removalChunkIndex.y != prevRemovalChunkIndex.y)
    {
      chunksBuffer.RemoveAll((data) => {
        if (removalAbsoluteChunkIndex.y - data.y > deleteThreshold) return true; 
        return false;
      });
    }
  }

  // Might need formatting instead of copy and paste, I was fucking lazy
  private void GenerateChunkWithMuliplier(
    int xn, int yn, int2 indices, 
    bool ignoreRemoval = false, 
    bool removeCache = false,
    bool moveChunk = false
  )
  {
    int indexX = indices.x;
    int indexY = indices.y + chunkLoopMultiplier * heightLoopMultiplier;

    int xRange = (int)Math.Floor((xn - 1) / 2f);
    int yRange = (int)Math.Floor((yn - 1) / 2f);

    if (removeCache)
    {
      foreach (var prevChunkCache in chunksCache)
      {
        if (prevChunkCache == null) continue;

        Chunk prevChunk = prevChunkCache.chunk;
        Destroy(prevChunk.gameObject);
      }
      chunksCache = new ChunkCache[chunkWidth * chunkHeight];
    } 

    // Remove any chunks that are out of player pre-defined region
    foreach (var prevChunkCache in chunksCache)
    {
      if (prevChunkCache == null) continue;
      Chunk prevChunk = prevChunkCache.chunk;

      // WARNING: Potential bugs, need to look into this
      if (!ignoreRemoval && prevChunk.y < (removalAbsoluteChunkIndex.y- deleteThreshold))
      {
        Destroy(prevChunk.gameObject);
        continue;
      }

      if (prevChunk.x < indexX - xRange || prevChunk.x > indexX + xRange || prevChunk.y < indexY - yRange || prevChunk.y > indexY + yRange)
      {
        // Update buffered data before deleting chunk (Have to do it one-by-one for each attribute for some reason)
        ChunkData prevChunkData = prevChunk.GetData();
        prevChunkCache.chunkBufferedData.x = prevChunkData.x;
        prevChunkCache.chunkBufferedData.y = prevChunkData.y;
        prevChunkCache.chunkBufferedData.isChallenge = prevChunkData.isChallenge;
        prevChunkCache.chunkBufferedData.isSafeZone = prevChunkData.isSafeZone;
        prevChunkCache.chunkBufferedData.chunkObjects = prevChunkData.chunkObjects;
        
        Destroy(prevChunk.gameObject);
      }
    }

    ChunkCache[] newCache = new ChunkCache[chunkWidth * chunkHeight];

    int deltaY = -(maxLoopHeight * heightLoopMultiplier);

    for (int i = -xRange; i <= xRange; i++)
    {
      for (int j = -yRange; j <= yRange; j++)
      {
        int newChunkIndexX = indexX + i;
        int newChunkIndexY = indexY + j;

        int relativeChunkIndexY = indices.y + j;

        int chunkCacheIndex = i + xRange + (j + yRange) * xn;


        // WARNING: Potential bugs, need to look into this
        // If generated chunk is in deleted region below shredder -> skip that chunk
        if (!ignoreRemoval && newChunkIndexY < (removalAbsoluteChunkIndex.y - deleteThreshold))
        {
          continue;
        }

        ChunkData existingChunkBufferedData = FindBufferChunk(newChunkIndexX, newChunkIndexY, chunksBuffer);

        // New Chunks
        if (existingChunkBufferedData == null)
        {
          Vector2 chunkPos = new Vector2(
            newChunkIndexX * chunkPrefab.rectTransform.rect.width, 
            relativeChunkIndexY * chunkPrefab.rectTransform.rect.height
          );
          Chunk chunk = CreateChunk(newChunkIndexX, newChunkIndexY, chunkPos);

          ChunkData chunkData = chunk.GetData();

          chunksBuffer.Add(chunkData);

          newCache[chunkCacheIndex] = new()
          {
            chunk = chunk,
            chunkBufferedData = chunkData,
          };
        }
        else
        {
          // Using previou cached chunk if exist
          ChunkCache cachedChunk = FindCacheChunk(newChunkIndexX, newChunkIndexY, chunksCache);
          if (cachedChunk != null)
          {
            newCache[chunkCacheIndex] = cachedChunk;
            
            if (moveChunk)
            {
              Vector2 chunkPos = new Vector2(
                newChunkIndexX * chunkPrefab.rectTransform.rect.width, 
                relativeChunkIndexY * chunkPrefab.rectTransform.rect.height
              );

              cachedChunk.chunk.Move(chunkPos);
            }
          }
          else // Create a new one with buffered data
          {
            Vector2 chunkPos = new Vector2(
              newChunkIndexX * chunkPrefab.rectTransform.rect.width, 
              relativeChunkIndexY * chunkPrefab.rectTransform.rect.height
            );

            Chunk chunk = CreateChunk(newChunkIndexX, newChunkIndexY, chunkPos, existingChunkBufferedData);

            newCache[chunkCacheIndex] = new()
            {
              chunk = chunk,
              chunkBufferedData = existingChunkBufferedData,
            };
          }
        }
      }
    }

    // Update with new cache
    chunksCache = newCache;
  }

  /// <summary>
  /// Generate surrounding chunks 
  /// </summary>
  private void GenerateChunks(int xn, int yn, int2 indices, bool ignoreRemoval = false)
  {
    int indexX = indices.x;
    int indexY = indices.y;

    int xRange = (int)Math.Floor((xn - 1) / 2f);
    int yRange = (int)Math.Floor((yn - 1) / 2f);

    // Remove any chunks that are out of player pre-defined region
    foreach (var prevChunkCache in chunksCache)
    {
      if (prevChunkCache == null) continue;
      Chunk prevChunk = prevChunkCache.chunk;

      // WARNING: Potential bugs, need to look into this
      if (!ignoreRemoval && prevChunk.y < (removalAbsoluteChunkIndex.y - deleteThreshold))
      {
        Destroy(prevChunk.gameObject);
        continue;
      }

      if (prevChunk.x < indexX - xRange || prevChunk.x > indexX + xRange || prevChunk.y < indexY - yRange || prevChunk.y > indexY + yRange)
      {
        // Update buffered data before deleting chunk (Have to do it one-by-one for each attribute for some reason)
        ChunkData prevChunkData = prevChunk.GetData();
        prevChunkCache.chunkBufferedData.x = prevChunkData.x;
        prevChunkCache.chunkBufferedData.y = prevChunkData.y;
        prevChunkCache.chunkBufferedData.chunkObjects = prevChunkData.chunkObjects;
        
        Destroy(prevChunk.gameObject);
      }
    }

    ChunkCache[] newCache = new ChunkCache[chunkWidth * chunkHeight];

    for (int i = -xRange; i <= xRange; i++)
    {
      for (int j = -yRange; j <= yRange; j++)
      {
        int newChunkIndexX = indexX + i;
        int newChunkIndexY = indexY + j;
        int chunkCacheIndex = i + xRange + (j + yRange) * xn;

        // WARNING: Potential bugs, need to look into this
        // If generated chunk is in deleted region below shredder -> skip that chunk
        if (!ignoreRemoval && newChunkIndexY < (removalAbsoluteChunkIndex.y - deleteThreshold))
          continue;

        ChunkData existingChunkBufferedData = FindBufferChunk(newChunkIndexX, newChunkIndexY, chunksBuffer);

        // New Chunks
        if (existingChunkBufferedData == null)
        {
          Vector2 chunkPos = new Vector2(newChunkIndexX * chunkPrefab.rectTransform.rect.width, newChunkIndexY * chunkPrefab.rectTransform.rect.height);
          Chunk chunk = CreateChunk(newChunkIndexX, newChunkIndexY, chunkPos);

          ChunkData chunkData = chunk.GetData();

          chunksBuffer.Add(chunkData);

          newCache[chunkCacheIndex] = new()
          {
            chunk = chunk,
            chunkBufferedData = chunkData,
          };
        }
        else
        {
          // Using previou cached chunk if exist
          ChunkCache cachedChunk = FindCacheChunk(newChunkIndexX, newChunkIndexY, chunksCache);
          if (cachedChunk != null)
          {
            newCache[chunkCacheIndex] = cachedChunk;
          }
          else // Create a new one with buffered data
          {
            Vector2 chunkPos = new Vector2(newChunkIndexX * chunkPrefab.rectTransform.rect.width, newChunkIndexY * chunkPrefab.rectTransform.rect.height);
            Chunk chunk = CreateChunk(newChunkIndexX, newChunkIndexY, chunkPos, existingChunkBufferedData);

            newCache[chunkCacheIndex] = new()
            {
              chunk = chunk,
              chunkBufferedData = existingChunkBufferedData,
            };
          }
        }
      }
    }

    // Update with new cache
    chunksCache = newCache;
  }

  private Chunk CreateChunk(int indexX, int indexY, Vector2 chunkPos, ChunkData chunkData = null)
  {
    Chunk chunk = Instantiate(chunkPrefab, chunkPos, Quaternion.identity);

    chunk.Setup(indexX, indexY, chunkData);
  
    return chunk;
  }
  
  private IEnumerator DelayedAction(float delay = 0.2f, Action action = null)
  {
    if (action == null) yield break;

    yield return new WaitForSeconds(delay);
    
    action?.Invoke();
  }

}
