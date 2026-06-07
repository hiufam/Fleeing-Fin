using System;
using System.Collections.Generic;
using UnityEngine;

class TerrainView : MonoBehaviour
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

    int chunkIndexX = (int)Math.Floor(playerPos.x / chunkPrefab.rectTransform.rect.width);
    int chunkIndexY = (int)Math.Floor(playerPos.y / chunkPrefab.rectTransform.rect.height);

    string playerChunkIndex = chunkIndexX + "" + chunkIndexY;
    if (playerChunkIndex != prevPlayerChunkIndex || prevPlayerChunkIndex == null) 
    {
      GenerateChunks(3, 3, playerPos);
    }

    prevPlayerChunkIndex = playerChunkIndex;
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

        string chunkId = newChunkIndexX + "" + newChunkIndexY;

        if (!chunks.ContainsKey(chunkId)) {
          Vector2 chunkPos = new Vector2(newChunkIndexX * chunkPrefab.rectTransform.rect.width, newChunkIndexY * chunkPrefab.rectTransform.rect.height);
          Chunk chunk = Instantiate(chunkPrefab, chunkPos, Quaternion.identity);
          chunks.Add(chunkId, chunk);
        }
      }
    }
  }
}
