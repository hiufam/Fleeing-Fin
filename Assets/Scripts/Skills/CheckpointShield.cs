
using Unity.Mathematics;
using UnityEngine;

public class CheckpointShield : Skill
{
  public int checkPointYIndex = 0;

  public override SkillType SkillType { get => SkillType.CheckpointShield; }

  private int saveZonePerChunks;
  private TerrainView terrainView;

  private void Awake()
  {
    terrainView = TerrainView.Instance;
  }

  private void Start()
  {
    saveZonePerChunks = terrainView.saveZonePerChunks;
    terrainView.onAbsoluteIndicesChange += OnPlayerIndicesChange;
  }

  public override void Activate()
  {
    base.Activate();

    checkPointYIndex += saveZonePerChunks;
  }

  public override void Deactivate()
  {
    base.Deactivate();

    checkPointYIndex = 0;
  }

  private void OnPlayerIndicesChange(int2 indices) 
  {
    if (!skillActivated) return;
    if (indices.y >= checkPointYIndex)
    {
      checkPointYIndex += saveZonePerChunks;

      if (TryGetComponent(out ShieldComponent shieldComponent))
      {
        shieldComponent.AffectShield(+1);
      }
    }
  }
}
