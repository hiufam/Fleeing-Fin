
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public struct SkillsSaveData
{
  public SkillType[] skillTypes;
}

public class SkillsSet : MonoBehaviour, ISaveable<SkillsSaveData>
{
  [Header("UI")]
  public SkillSlots skillSlots;

  public List<SkillType> skills = new();
  
  public bool ContainSkill(int i)
  {
    SkillType skillType = (SkillType)i;
    return skills.Contains(skillType);
  }

  public bool AddSkill(int i)
  {
    if (!Enum.IsDefined(typeof(SkillType), i)) return false;

    SkillType skillType = (SkillType)i;
    
    if (skills.Contains(skillType)) return false;
    skills.Add(skillType);

    return true;
  }

  public bool RemoveSkill(int type)
  {
    if (!Enum.IsDefined(typeof(SkillType), type)) return false;

    SkillType skillType = (SkillType)type;
    
    if (!skills.Contains(skillType)) return false;
    skills.Remove(skillType);
  
    return true;
  }

  #region Load and Save
  public void Load(SkillsSaveData data)
  {
    skills = data.skillTypes.ToList();
  }

  public void Save(ref SkillsSaveData data)
  {
    data.skillTypes = skills.ToArray();
  }
  #endregion
}
