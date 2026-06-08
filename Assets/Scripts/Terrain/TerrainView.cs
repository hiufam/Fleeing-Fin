using System;
using System.Collections.Generic;
using UnityEngine;

public class TerrainView : MonoBehaviour
{
  [SerializeField] private Chunk chunkPrefab;
  [SerializeField] private Player player;


  private string prevPlayerChunkIndex = null;
  private Dictionary<string, Chunk> chunks = new Dictionary<string, Chunk>();

  void Start()
  {
  }

  void Update()
  {
    Vector2 playerPos = player.transform.position;
    int[] indices = GetPositionChunkIndices(playerPos);

    string playerChunkIndex = indices[0] + "_" + indices[1];
    if (playerChunkIndex != prevPlayerChunkIndex || prevPlayerChunkIndex == null) 
    {
      GenerateChunks(3, 3, playerPos);
    }

    prevPlayerChunkIndex = playerChunkIndex;
  }

  public int[] GetPositionChunkIndices(Vector2 pos)
  {
    int chunkIndexX = (int)Math.Floor(pos.x / chunkPrefab.rectTransform.rect.width);
    int chunkIndexY = (int)Math.Floor(pos.y / chunkPrefab.rectTransform.rect.height);
    return new int[] { chunkIndexX, chunkIndexY };
  }

  public Dictionary<string, Chunk> GetChunks()
  {
    return chunks;
  }

  public int[] GetChunkIndices(string id)
  {
    string[] indices = id.Split('_');
    return new int[] {int.Parse(indices[0]), int.Parse(indices[1])};
  }

  public void RemoveChunk(string id)
  {
    Chunk chunk = chunks[id];
    chunks.Remove(id);
    Destroy(chunk.gameObject);
  }

  /// <summary>
  /// Generate surrounding chunks 
  /// </summary>
  private void GenerateChunks(int xn, int yn, Vector2 pos)
  {
    int chunkIndexX = (int)Math.Floor(pos.x / chunkPrefab.rectTransform.rect.width);
    int chunkIndexY = (int)Math.Floor(pos.y / chunkPrefab.rectTransform.rect.height);

    int xRange = (int)Math.Floor((xn - 1) / 2f);
    int yRange = (int)Math.Floor((yn - 1) / 2f);

    for (int i = -xRange; i <= xRange; i++)
    {
      for (int j = -yRange; j <= yRange; j++)
      {
        int newChunkIndexX = chunkIndexX + i;
        int newChunkIndexY = chunkIndexY + j;

        string chunkId = newChunkIndexX + "_" + newChunkIndexY;

        if (!chunks.ContainsKey(chunkId)) {
          Vector2 chunkPos = new Vector2(newChunkIndexX * chunkPrefab.rectTransform.rect.width, newChunkIndexY * chunkPrefab.rectTransform.rect.height);
          Chunk chunk = Instantiate(chunkPrefab, chunkPos, Quaternion.identity);
          chunks.Add(chunkId, chunk);
        }
      }
    }
  }
}
