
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

    SkillComponentHelper(skillType, "add");

    return true;
  }

  public bool RemoveSkill(int type)
  {
    if (!Enum.IsDefined(typeof(SkillType), type)) return false;

    SkillType skillType = (SkillType)type;
    
    if (!skills.Contains(skillType)) return false;
    skills.Remove(skillType);
  
    SkillComponentHelper(skillType, "remove");

    return true;
  }

  // either "add" or "remove" for rule
  private void SkillComponentHelper(SkillType type, string rule)
  {
    switch (type)
    {
      case SkillType.AdditionalHearts:
        ModifierComponent<AdditionalHearts>(gameObject, rule, ActivateSkill, DeactivateSkill);
        return; 

      case SkillType.CoinMagnet:
        ModifierComponent<CoinMagnet>(gameObject, rule, ActivateSkill, DeactivateSkill);
        return; 

      default: 
        return;
    }
  }

  private void ActivateSkill(Skill skill)
  {
    skill.Activate();
  }

  private void DeactivateSkill(Skill skill)
  {
    skill.Deactivate();
  }

  private void ModifierComponent<T>(GameObject go, string rule, Action<T> afterAdd, Action<T> beforeRemove) where T : MonoBehaviour
  {
    if (rule == "add")
    {
      T component = go.AddComponent<T>();
      afterAdd?.Invoke(component);
    }    

    if (rule == "remove")
    {
      if (go.TryGetComponent(out T component))
      {
        beforeRemove?.Invoke(component);
        Destroy(component);
      }
    }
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
