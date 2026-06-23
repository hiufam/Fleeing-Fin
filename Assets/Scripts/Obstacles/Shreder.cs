using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Shreder : MonoBehaviour
{
  public Player player;
  public TerrainView terrainView;

  public float speed = 1f;

  // Start is called once before the first execution of Update after the MonoBehaviour is created
  void Start()
  {

  }

  // Update is called once per frame
  void Update()
  {
    // Remove chunks that are 2 y-chunk-indices below sweeper
    List<string> removableChunkIds = new List<string>();

    int2 posChunkIndices = terrainView.GetPositionChunkIndices(transform.position);
    foreach(KeyValuePair<string, Chunk> entry in terrainView.GetChunks())
    {
      int[] indices = terrainView.GetChunkIndices(entry.Key);
      if (posChunkIndices.y - indices[1] >= 2)
      {
        removableChunkIds.Add(entry.Key);
      }
    }

    removableChunkIds.ForEach((id) =>
    {
      terrainView.RemoveChunk(id);
    });
  }

  void FixedUpdate()
  {
    transform.position = new Vector2(player.transform.position.x, transform.position.y);

    Vector3 movement = new Vector3(0, 1);
    transform.position += speed * Time.deltaTime * movement;
  }
}
