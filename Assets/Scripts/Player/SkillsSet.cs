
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
  public List<SkillType> skills = new List<SkillType>();
  
  public bool AddSkill(int i)
  {
    if (!Enum.IsDefined(typeof(SkillType), i)) return false;

    SkillType skillType = (SkillType)i;
    
    if (skills.Contains(skillType)) return false;
    skills.Add(skillType);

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
