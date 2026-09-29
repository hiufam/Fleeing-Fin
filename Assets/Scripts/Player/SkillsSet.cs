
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

  [Header("Attributes")]
  public List<SkillType> skills = new();
  private List<Skill> skillComponents = new();

  private Player player;


  public void Awake()
  {
    player = GetComponent<Player>();
  }


  public bool ContainSkill(int i)
  {
    SkillType skillType = (SkillType)i;
    return skills.Contains(skillType);
  }

  public bool FindSkillComponent<T>(SkillType type, out T com) where T : Skill
  {
    com = (T)skillComponents.Find((i) => i.SkillType == type);
    return com != null;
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

  public void DisableAll()
  {
    skillComponents.ForEach((c) => c.enabled = false);
  }

  public void EnableAll()
  {
    skillComponents.ForEach((c) => c.enabled = true);    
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

  public void ActivateAllSkills()
  {
    foreach (var item in skillComponents)
      if (item != null) item.Activate();
  }

  public void DeactivateAllSkills()
  {
    foreach (var item in skillComponents)
      if (item != null) item.Deactivate();
  }

  // either "add" or "remove" for rule
  private void SkillComponentHelper(SkillType type, string rule)
  {
    switch (type)
    {
      case SkillType.AdditionalHearts:
        ModifierComponent<AdditionalHearts>(gameObject, rule, AddSkillComponent, RemoveSkillComponent);
        return; 

      case SkillType.CoinMagnet:
        ModifierComponent<CoinMagnet>(gameObject, rule, AddSkillComponent, RemoveSkillComponent);
        return; 

      case SkillType.EMPField:
        ModifierComponent<EMPField>(gameObject, rule, AddSkillComponent, RemoveSkillComponent);
        return; 

      case SkillType.AdditionalShields:
        ModifierComponent<AdditionalShields>(gameObject, rule, AddSkillComponent, RemoveSkillComponent);
        return;

      case SkillType.CheckpointShield:
        ModifierComponent<CheckpointShield>(gameObject, rule, AddSkillComponent, RemoveSkillComponent);
        return;
 
      case SkillType.DestructiveBullet:
        ModifierComponent<DestructiveBullet>(gameObject, rule, (skill) =>
          {
            skill.Initialize(player);
            AddSkillComponent(skill);
          },
          RemoveSkillComponent
        );
        return;

      case SkillType.DamageNuke:
        ModifierComponent<DamageNuke>(gameObject, rule, (skill) =>
          {
            skill.Initialize(player);
            AddSkillComponent(skill);
          }, 
          RemoveSkillComponent
        );
        return;

      case SkillType.DoubleCoin:
        ModifierComponent<DoubleCoin>(gameObject, rule, (skill) =>
          {
            skill.Initialize(player);
            AddSkillComponent(skill);
          },
           RemoveSkillComponent
        );
        return;
 
      case SkillType.RocketJammer:
        ModifierComponent<RocketJammer>(gameObject, rule, AddSkillComponent, RemoveSkillComponent);
        return;

      case SkillType.SlowFalling:
        ModifierComponent<SlowFalling>(gameObject, rule, (skill) =>
          {
            skill.Initialize(player);
            AddSkillComponent(skill);
          },
           RemoveSkillComponent
        );
        return;

      case SkillType.Fishmael:
        ModifierComponent<FishmaelS>(gameObject, rule, (skill) =>
          {
            skill.Initialize(player);
            AddSkillComponent(skill);
          },
           RemoveSkillComponent
        );
        return;

      case SkillType.DeepseaHuntressHeadpiece:
        ModifierComponent<DeepseaHuntressHeadpiece>(gameObject, rule, AddSkillComponent, RemoveSkillComponent);
        return;

      case SkillType.PaidDemolition:
        ModifierComponent<PaidDemolition>(gameObject, rule, (skill) =>
          {
            skill.Initialize(player);
            AddSkillComponent(skill);
          },
           RemoveSkillComponent
        );        
        return;
      
      case SkillType.PackedPowderShell:
        ModifierComponent<PackedPowderShell>(gameObject, rule, (skill) =>
          {
            skill.Initialize(player);
            AddSkillComponent(skill);
          },
           RemoveSkillComponent
        );        
        return;

      case SkillType.SpikeShield:
        ModifierComponent<SpikeShieldS>(gameObject, rule, (skill) =>
          {
            skill.Initialize(player);
            AddSkillComponent(skill);
          },
           RemoveSkillComponent
        );        
        return;

      case SkillType.SuperShotgun:
        ModifierComponent<SuperShotgun>(gameObject, rule, (skill) =>
          {
            skill.Initialize(player);
            AddSkillComponent(skill);
          },
           RemoveSkillComponent
        );        
        return;

      case SkillType.InvulnerabilityExtender:
        ModifierComponent<InvulnerabilityExtender>(gameObject, rule, (skill) =>
          {
            skill.Initialize(player);
            AddSkillComponent(skill);
          },
          RemoveSkillComponent
        );        
        return;
 
      case SkillType.LifeSteal:
        ModifierComponent<LifeSteal>(gameObject, rule, AddSkillComponent, RemoveSkillComponent);
        return;
 
      default: 
        return;
    }
  }

  private void AddSkillComponent(Skill skill)
  {
    skillComponents.Add(skill);
  }

  private void RemoveSkillComponent(Skill skill)
  {
    skill.Deactivate();
    skillComponents.Remove(skill);
  }

  private void ModifierComponent<T>(GameObject go, string rule, Action<T> afterAdd = null, Action<T> beforeRemove = null) where T : MonoBehaviour
  {
    if (rule == "add")
    {
      if (!go.TryGetComponent(out T existingComponent))
      {
        T component = go.AddComponent<T>();
        afterAdd?.Invoke(component);
      }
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
    skills.ForEach((skill) => SkillComponentHelper(skill, "add"));
  }

  public void Save(ref SkillsSaveData data)
  {
    data.skillTypes = skills.ToArray();
  }
  #endregion
}
