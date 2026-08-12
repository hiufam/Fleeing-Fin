using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ChunkSprite {
  public int spawnWeight;
  public Sprite sprite;
  public WallColliders WallColliders;
}

[CreateAssetMenu(fileName = "ChunkSpritesManagerScriptable", menuName = "Scriptable Objects/Manager/ChunkSpritesManagerScriptable")]
public class ChunkSpritesManagerScriptable : ScriptableObject
{
  public List<ChunkSprite> chunkSprites;

}
