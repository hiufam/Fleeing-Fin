
using System;
using UnityEngine;

[Serializable]
public struct SkillsSaveData
{
  public SkilType[] skillTypes;
}

public class SkillsSet : MonoBehaviour, ISaveable<SkillsSaveData>
{
  public SkilType[] skills;

  public void Load(SkillsSaveData data)
  {
    
  }

  public void Save(ref SkillsSaveData data)
  {
  }
}
