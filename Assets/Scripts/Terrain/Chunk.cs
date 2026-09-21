using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Newtonsoft.Json;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;

[Serializable]
public struct ChunkDifficulty
{
  [UnityEngine.Range(1, 100)] 
  [Tooltip("DO NOT set it to above 90.")]
  public float objectsDensityScale;  
}

public struct ChunkItem
{
  public int weight;
  public int maxInstances;
  public ChunkObject prefab;
  public object initScriptableData;

  public ChunkItem(int weight, int maxInstances, ChunkObject prefab, object initScriptableData = null)
  {
    this.weight = weight;
    this.maxInstances = maxInstances;
    this.prefab = prefab;
    this.initScriptableData = initScriptableData;
  }
}

public struct ChunkSpriteItem
{
  public int weight;
  public Sprite sprite;
  public WallColliders WallColliders;

  public ChunkSpriteItem(int weight, Sprite sprite, WallColliders WallColliders)
  {
    this.weight = weight;
    this.sprite = sprite;
    this.WallColliders = WallColliders;
  }
}

[Serializable]
public class ChunkData
{
  public int x;
  public int y;
  public float heightMultipler;
  public bool isSafeZone;
  public bool isChallenge;
  public bool isCustom;
  public Color color;
  public ChunkObjectData[] chunkObjects;
  public Sprite sprite;
  public WallColliders wallColliders;
}

public class Chunk : MonoBehaviour
{
  [Header("Misc")]
  public SpriteRenderer spriteRenderer;
  public Sprite originChunkSprite;
  public List<ChunkObject> chunkObjects = new List<ChunkObject>();
  public Dictionary<ObjectType, int> chunkObjectsCount = new Dictionary<ObjectType, int>();
  public List<ChunkItem> items = new List<ChunkItem>();
  public List<ChunkSpriteItem> spriteItems = new List<ChunkSpriteItem>();
  public Vector2 npcSpawnOffset = new Vector2(0, 2);

  [Header("Object")]
  public int x;
  public int y;
  public bool isSafeZone = false;
  public bool isChallenge = false;
  public bool isCustomChunk = false;
  public int padding = 0;
  public int chunkWidth = 20;
  public int chunkHeight = 20;
  public float minimumDistanceBetweenObjects = 5f;
  public int randomSampling = 20;
  public RectTransform rectTransform;

  [Header("Shader")]
  [SerializeField] private Renderer wallRenderer;
  [SerializeField] private Color[] wallColors;
  [SerializeField] private ColorSwap colorSwap;


  [Header("Debugging")]
  public Color color;

  private int saveZonePerChunks = 21; // Default value of 21
  private int chunkIndex;
  private float customChunkChance;
  private Rect spriteRect = new Rect(4, 4, 192, 192);
  private Vector2 center;
  private Vector2 offset;
  private Vector2 originPadding;
  private TerrainView terrainView;
  private GameManager gameManager;
  private ChallengeManager challengeManager;
  private WallColliders wallColliders;
  private Collider2D[] colliders;
  private CustomChunkScriptable[] customChunks;
  private ChunkObjectsManagerScriptable objectsManager;
  private ChunkSpritesManagerScriptable spritesManager;
  private NPCManagerScriptable NPCManager;
  private CustomChunksManagerScriptable customChunksManager;
  
  public void OnDestroy()
  {
    // NOTE: this part can be optimized better
    chunkObjects.ForEach((o) =>
    {
      if (o != null && o.gameObject.activeSelf)
      {
        // Destroy(o.gameObject);
        ChunkObjectsPool chunkObjectsPool = terrainView.chunkObjectsPools.GetValueOrDefault(o.Type);
        chunkObjectsPool.pool.Release(o);
      }
    });
  }

  void Awake()
  {
    terrainView = TerrainView.Instance;
    gameManager = GameManager.Instance;
    challengeManager = ChallengeManager.Instance;

    saveZonePerChunks = terrainView.saveZonePerChunks;
    objectsManager = gameManager.chunkObjectsManager;
    spritesManager = gameManager.chunkSpritesManager;
    NPCManager = gameManager.NPCManager;
    customChunksManager = gameManager.customChunkManager;

    customChunkChance = terrainView.customChunkChance;
    customChunks = customChunksManager.items;
    chunkIndex = (int)(transform.position.y / chunkHeight);

    SetupDifficulty();
    InitWalls();
    InitObjects();

    offset = new Vector2(rectTransform.rect.width / 2, rectTransform.rect.height / 2);
    center = (Vector2)rectTransform.position + offset;
    originPadding = new Vector2(padding / 2, padding / 2);
    chunkWidth -= padding;
    chunkHeight -= padding;
  }

  void Start()
  {
    int heightMultipler = terrainView.heightLoopMultiplier;
    int chunkMultiplier = terrainView.chunkLoopMultiplier;

    int chunkColorIndex = Mathf.Abs((chunkIndex + heightMultipler * chunkMultiplier) / saveZonePerChunks) % 4;

    // wallRenderer.material.SetVector("_TargetColor", wallColors[chunkColorIndex]);
    // wallRenderer.material.SetVector("_TargetColor2", wallColors[chunkColorIndex]);
    colorSwap.SetReplacementColor(new Color32[] {wallColors[chunkColorIndex], wallColors[chunkColorIndex]}, spriteRect);
  }

  public ChunkData GetData()
  {
    Vector2 chunkBottomLeft = (Vector2)rectTransform.position;

    ChunkObjectData[] objectDatas = chunkObjects.Select(o => new ChunkObjectData()
    {
      data = o.GetData(),
      type = o.Type,
      position = { 
        x = o.transform.position.x - chunkBottomLeft.x, 
        y = o.transform.position.y - chunkBottomLeft.y 
      },
    }).ToArray();

    return new()
    {
      chunkObjects = objectDatas,
      x = x,
      y = y,
      color = color,
      isSafeZone = isSafeZone,
      isChallenge = isChallenge,
      isCustom = isCustomChunk,
      sprite = spriteRenderer.sprite,
      wallColliders = wallColliders,
    };
  }

  public void Setup(int x, int y, ChunkData data = null)
  {
    this.x = x;
    this.y = y;

    SetupProperties(data);
    SetupWall(data);
    SetupObjects(data);
  }

  public void Move(Vector3 newPos)
  {
    Vector3 pDif = newPos - transform.position;

    transform.position = newPos;
    chunkObjects.ForEach((cObj) =>
    {
      cObj.transform.position += pDif; 
    });
  }

  private void SetupProperties(ChunkData data = null)
  {
    if (data != null)
    {
      isChallenge = data.isChallenge;
      isSafeZone = data.isSafeZone;
      isCustomChunk = data.isCustom;
    }
    else
    {
      // For every n - 1 chunks there is a safe zone 
      // NOTE: Some objects might get despawned if they go to safe zone
      if (y % saveZonePerChunks == 0)
        isSafeZone = true;

      if (challengeManager.isDoingChallenge ||
        (y >= challengeManager.currentChallengeChunkIndicesRange[0] && 
        y <= challengeManager.currentChallengeChunkIndicesRange[1])) 
        isChallenge = true;

      float customChunkRoll = UnityEngine.Random.value; 
      
      if (customChunkRoll <= customChunkChance)
        isCustomChunk = true;
    }
  }

  public void SetupWall(ChunkData data = null)
  {
    if (isSafeZone && y == 0)
      spriteRenderer.sprite = originChunkSprite;

    if (isSafeZone || isChallenge) return;
    
    if (data != null)
    {
      SetupExistingWall(data);
    }
    else
    {
      SetupNewWall();
    }
  }

  public void SetupObjects(ChunkData data = null)
  {
    
    if (data != null)
    {
      SetupExistingObjects(data);
    }
    else
    {
      if (isSafeZone) return;

      // Challenge Chunk
      if (isChallenge)
      {        
        if (challengeManager.allowObstacles)
        {
          float overrideObjectsDensityScale = challengeManager.difficulty.overrideObjectsDensityScale;
          minimumDistanceBetweenObjects = Mathf.Max(20f * (1f - overrideObjectsDensityScale / 100f), 0.1f);
          
          SetupNewObjects(challengeManager.difficulty.obstacles);
        }

        return;
      }

      // Custom Chunk
      if (isCustomChunk)
      {
        int randomIndex = UnityEngine.Random.Range(0, customChunks.Length);

        CustomChunkScriptable customChunk = customChunks[randomIndex];
        SpawnCustomChunk(customChunk);

        return;
      }
      
      SetupNewObjects();
      SetupNewNPCs(); 
    }    
  }

  private void InitObjects()
  {
    if (objectsManager)
    {
      objectsManager.items.ForEach((o) =>
      {
        items.Add(new ChunkItem(o.spawnWeight, o.maxInstances, o.prefab, o.variantData));
      });
    }
  }

  private void InitWalls()
  {
    if (spritesManager)
    {
      spritesManager.chunkSprites.ForEach((o) =>
      {
        spriteItems.Add(new ChunkSpriteItem(o.spawnWeight, o.sprite, o.WallColliders));
      });
    }
  }

  private void SetupDifficulty()
  {
    if (!gameManager) return;

    ChunkDifficulty chunkDifficulty = gameManager.GetChunkDifficulty();
    minimumDistanceBetweenObjects = Mathf.Max(20f * (1f - chunkDifficulty.objectsDensityScale / 100f), 0.1f);
  }

  private void SetupNewObjects(ObjectType[] allowTypes = null)
  {
    Vector2 chunkBottomLeft = (Vector2)rectTransform.position + originPadding;

    PoissonDiskSampling(minimumDistanceBetweenObjects, randomSampling).ForEach((p) =>
    {
      Vector2 spawnPosition = p + chunkBottomLeft;
      ChunkItem? ChunkItem = PickItem(allowTypes);

      if (ChunkItem == null) return;
      
      ObjectType objectType = ChunkItem.Value.prefab.Type;
      // NOTE: this part could be made better
      // ChunkObject o = Instantiate(ChunkItem.Value.prefab, spawnPosition, Quaternion.identity);
      ChunkObjectsPool chunkObjectsPool = terrainView.chunkObjectsPools.GetValueOrDefault(objectType);
      
      ChunkObject o = chunkObjectsPool.pool.Get();

      o.Init(spawnPosition, this);
      o.LoadInitData(ChunkItem.Value.initScriptableData);

      chunkObjects.Add(o);

      if (chunkObjectsCount.TryGetValue(objectType, out int currentValue))
        chunkObjectsCount[objectType] = currentValue + 1;
      else 
        chunkObjectsCount[objectType] = 1; 
    });

    // Debugging
    // Color color = new Color(UnityEngine.Random.Range(0F,1F), UnityEngine.Random.Range(0, 1F), UnityEngine.Random.Range(0, 1F), 0.68f);
    // spriteRenderer.color = color;
    // this.color = color;
  }

  private void SetupNewWall()
  {
    // Draw background
    ChunkSpriteItem? spriteItem = PickSprite();
    spriteRenderer.sprite = spriteItem.Value.sprite;

    wallColliders = spriteItem.Value.WallColliders;
    if (wallColliders != null)
    {
      WallColliders wallCollidersInstance = Instantiate(wallColliders, Vector2.zero, Quaternion.identity);
      wallCollidersInstance.transform.SetParent(transform);
      wallCollidersInstance.transform.localPosition = offset;
    
      colliders = wallColliders.colliders;
    }
  }

  private void SetupNewNPCs()
  {
    if (colliders != null)
    {
      foreach (Collider2D collider in colliders)
      {
        Vector2 spawnPostion = center + (Vector2)collider.bounds.center + npcSpawnOffset;

        ChunkObjectsPool chunkObjectsPool = terrainView.chunkObjectsPools.GetValueOrDefault(ObjectType.NPC);
        ChunkObject o = chunkObjectsPool.pool.Get();
        o.Init(spawnPostion, this);

        chunkObjects.Add(o);
      }
    }
  }

  private void SpawnCustomChunk(CustomChunkScriptable customChunk)
  {
    float spacing = customChunk.spacing;
    Vector2 chunkBottomLeft = (Vector2)rectTransform.position;
    ObjectType[] customChunkObjectTypes = customChunk.objectTypes;
    
    if (customChunk.values == null) return;
    
    int[] chunkValues = customChunk.values;
    for (int i = 0; i < chunkValues.Length; i++)
    {
      int value = chunkValues[i];
      if (value == -1) continue;

      int2 coor = customChunk.GetIndices(i);

      // Change the poisition due to coordinate start from top right
      Vector2 spawnPosition = new Vector2(coor.x, customChunk.height - (coor.y + 1)) + chunkBottomLeft;

      ObjectType objectType = customChunkObjectTypes[value];

      ChunkObjectsPool chunkObjectsPool = terrainView.chunkObjectsPools.GetValueOrDefault(objectType);

      ChunkObject o = chunkObjectsPool.pool.Get();

      o.transform.position = spawnPosition;
      o.Chunk = this;

      // Special case for coin, to create wave like 
      if (objectType == ObjectType.Coin)
        ((Coin)o).SetupAnimator((int)spawnPosition.x);

      chunkObjects.Add(o);
    }
  }

  private void SetupExistingWall(ChunkData data)
  {
    // Draw existing background
    if (data.sprite != null)
    {
      spriteRenderer.sprite = data.sprite;
    }

    if (data.wallColliders != null)
    {
      wallColliders = data.wallColliders;

      WallColliders wallCollidersInstance = Instantiate(wallColliders, Vector2.zero, Quaternion.identity);
      wallCollidersInstance.transform.SetParent(transform);
      wallCollidersInstance.transform.localPosition = new Vector2(rectTransform.rect.width / 2, rectTransform.rect.height / 2);
    
      colliders = wallColliders.colliders;
    }
  }

  private void SetupExistingObjects(ChunkData data)
  {
    ChunkObjectData[] objectData = data.chunkObjects;
    List<Items> prefabItems = objectsManager.items;
    Vector2 chunkBottomLeft = (Vector2)rectTransform.position;

    foreach (ChunkObjectData od in objectData)
    {
      ObjectType objectType = od.type;
      // NOTE: this part can also be made better
      // ChunkObject o = Instantiate(prefabItems.Find((i) => i.objectType == od.type).prefab, new Vector2(od.position.x, od.position.y), Quaternion.identity);
      ChunkObjectsPool chunkObjectsPool = terrainView.chunkObjectsPools.GetValueOrDefault(objectType);
      ChunkObject o = chunkObjectsPool.pool.Get();
      Vector2 spawnPosition = new Vector2(od.position.x, od.position.y) + chunkBottomLeft;

      o.Init(spawnPosition, this);

      chunkObjects.Add(o);

      if (chunkObjectsCount.TryGetValue(objectType, out int currentValue))
        chunkObjectsCount[objectType] = currentValue + 1;
      else 
        chunkObjectsCount[objectType] = 1; 

      try
      {
        o.LoadData(od.data);
        // Loading data to object if any
      }
      catch (System.Exception)
      {
        Debug.Log(o.gameObject.name + " " + od.type);
        

        foreach(PropertyDescriptor descriptor in TypeDescriptor.GetProperties(od.data))
        {
          string name = descriptor.Name;
          object value = descriptor.GetValue(od.data);
          Console.WriteLine("{0}={1}", name, value);
        }
      }
    }

    // Debugging
    // spriteRenderer.color = data.color;
    // color = data.color;
  }

  // Source: https://sighack.com/post/poisson-disk-sampling-bridsons-algorithm
  private List<Vector2> PoissonDiskSampling(float radius, int k)
  {
    int N = 2;

    List<Vector2> points = new List<Vector2>();    
    List<Vector2> active = new List<Vector2>();    

    Vector2 p0 = new Vector2(UnityEngine.Random.Range(0, chunkWidth), UnityEngine.Random.Range(0, chunkHeight));

    float cellSize = (float)(radius/Math.Sqrt(N));

    int nCellsWidth = (int)Math.Ceiling(chunkWidth / cellSize) + 1;
    int nCellsHeight = (int)Math.Ceiling(chunkHeight / cellSize) + 1;

    Vector2?[,] grid = new Vector2? [nCellsWidth, nCellsHeight];
    for (int i = 0; i < nCellsWidth; i++)
    {
      for (int j = 0; j < nCellsHeight; j++)
      {
        grid[i, j] = null;
      }
    }

    InsertPoint(grid, p0, cellSize);
    points.Add(p0);
    active.Add(p0);

    while (active.Count > 0)
    {
      int randomIndex = UnityEngine.Random.Range(0, active.Count);
      Vector2 currPoint = active[randomIndex];

      bool found = false;
      for (int tries = 0; tries < k; tries++)
      { 
        float theta = UnityEngine.Random.Range(0, 360);
        float newRadius = UnityEngine.Random.Range(radius, radius * 2);

        float pNewX = (float)(currPoint.x + newRadius * Math.Cos(Mathf.Deg2Rad * theta));
        float pNewY = (float)(currPoint.y + newRadius * Math.Sin(Mathf.Deg2Rad * theta));
      
        Vector2 pointNew = new Vector2(pNewX, pNewY);

        if (!IsValidPoint(grid, nCellsWidth, nCellsHeight, pointNew, radius, cellSize))
        {
          continue;
        }

        points.Add(pointNew);
        InsertPoint(grid, pointNew, cellSize);
        active.Add(pointNew);
        found = true;
        break;
      }

      if (!found)
      {
        active.RemoveAt(randomIndex);
      }
    }

    return points;
  }

  private bool IsValidPoint(Vector2?[,] grid, int gWidth, int gHeight, Vector2 point, float radius, float cellSize)
  {
    if (point.x < 0 || point.x >= chunkWidth || point.y < 0 || point.y >= chunkHeight)
    {
      return false;
    }

    int xIndex = (int)Math.Floor(point.x / cellSize);
    int yIndex = (int)Math.Floor(point.y / cellSize);

    int i0 = Math.Max(xIndex - 1, 0);
    int i1 = Math.Min(xIndex + 1, gWidth - 1);
    int j0 = Math.Max(yIndex - 1, 0);
    int j1 = Math.Min(yIndex + 1, gHeight - 1);

    for (int i = i0; i <= i1; i++)
    {
      for (int j = j0; j <= j1; j++)
      {
        if (grid[i, j] != null)
        {
          Vector2 potentialSamplePoint = (Vector2)grid[i, j]; 
          if (Vector2.Distance(potentialSamplePoint, point) < radius)
          {
            return false;
          }
        }
      }
    }

    return true;
  }

  private void InsertPoint(Vector2?[,] grid, Vector2 point, float cellSize)
  {
    int xIndex = (int)Math.Floor(point.x / cellSize);
    int yIndex = (int)Math.Floor(point.y / cellSize);

    grid[xIndex, yIndex] = point;
  }
  private ChunkItem? PickItem(ObjectType[] allowTypes = null)
  {
    int totalWeight = 0;

    ChunkItem[] formattedItems = items.Where((item, index) =>
    {
      ObjectType objectType = item.prefab.Type;
      int maxInstancesCount = item.maxInstances;

      if ((chunkObjectsCount.TryGetValue(objectType, out int value) && value >= maxInstancesCount) || maxInstancesCount == 0)
        return false;
      
      if (allowTypes != null && allowTypes.Length > 0 && !allowTypes.Contains(objectType))
        return false;  

      return true;
    }).ToArray();

    foreach (ChunkItem item in formattedItems)
    {
      totalWeight += item.weight;
    }

    int roll = UnityEngine.Random.Range(0, totalWeight);

    int cumulative = 0;
    foreach (ChunkItem item in formattedItems)
    {
      cumulative += item.weight;
      if (roll < cumulative)
      {
        return item;
      }
    }

    return null;
  }

    private ChunkSpriteItem? PickSprite()
  {
    int totalWeight = 0;
    foreach (ChunkSpriteItem item in spriteItems)
    {
      totalWeight += item.weight;
    }

    int roll = UnityEngine.Random.Range(0, totalWeight);

    int cumulative = 0;
    foreach (ChunkSpriteItem item in spriteItems)
    {
      cumulative += item.weight;
      if (roll < cumulative)
      {
        return item;
      }
    }

    return null;
  }
}
