using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Shredder : MonoBehaviour
{
  public Player player;
  public int2 chunkIndex;
  public float speed = 1f;
  public int deleteThreshold = 3;
  public bool removeChunks = false;

  private TerrainView terrainView;
  private int2? previousChunkIndex;

  void Start()
  {
    terrainView = TerrainView.Instance;
  }

  // Update is called once per frame
  void Update()
  {
    Vector2 pos = transform.position;
    chunkIndex = terrainView.GetPositionChunkIndices(pos);
    
    UpdateChunkRemoval();

    previousChunkIndex = chunkIndex;
  }

  void FixedUpdate()
  {
    UpdateMovement();
  }

  private void UpdateChunkRemoval()
  {
    if (previousChunkIndex == null || 
        chunkIndex.y != previousChunkIndex.Value.y)
    {
      terrainView.chunksBuffer.RemoveAll((data) => chunkIndex.y - data.y > deleteThreshold);
    }
  }

  private void UpdateMovement()
  {
    transform.position = new Vector2(player.transform.position.x, transform.position.y);

    Vector3 movement = new Vector3(0, 1);
    transform.position += speed * Time.deltaTime * movement;
  }
}
