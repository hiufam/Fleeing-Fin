using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class FishmaelS : Skill
{
  public Fishmael fishmaelPrefab; 

  public override SkillType SkillType { get => SkillType.Fishmael; }
  
  private Player player;
  private Fishmael[] fishmaels;  
  private Coroutine removeRoutine;

  public void Initialize(Player player)
  {
    this.player = player;
  }

  public void Start()
  {
    fishmaelPrefab = GameManager.Instance.fishmaelPrefab;
    fishmaelPrefab.player = player;
  }

  public override void Activate()
  {
    base.Activate();

    if (removeRoutine != null)
    {
      StopCoroutine(removeRoutine); 

      for (int i = 0; i < fishmaels.Length; i++)
      {
        Fishmael instance = fishmaels[i];
        
        if (instance != null)
          Destroy(instance.gameObject);
      }

      removeRoutine = null;
    }

    fishmaels = new Fishmael[Mathf.Max(1, GameManager.Instance.fishmaelCounts)];

    for (int i = 0; i < fishmaels.Length; i++)
    {
      float dx = UnityEngine.Random.Range(-1f, 1f);
      float dy = UnityEngine.Random.Range(-1f, 1f);

      Fishmael instance = Instantiate(fishmaelPrefab, player.transform.position + new Vector3(dx, dy), Quaternion.identity);

      // Clamp maximum sound sources
      instance.Initialize(player, soundEnabled: i < 5);
      fishmaels[i] = instance;
    }
  }

  public override void Deactivate()
  {
    base.Deactivate();

    if (removeRoutine != null)
    {
      StopCoroutine(removeRoutine);
      
      for (int i = 0; i < fishmaels.Length; i++)
      {
        Fishmael instance = fishmaels[i];
        
        if (instance != null)
          Destroy(instance.gameObject);
      }

      removeRoutine = null;
    }
    else
      removeRoutine = StartCoroutine(RemoveCoroutine()); 
  }

  private IEnumerator RemoveCoroutine()
  {
    for (int i = 0; i < fishmaels.Length; i++)
    {
      Fishmael instance = fishmaels[i];
      instance.playerTransform = null;
    }

    yield return new WaitForSeconds(3);

    for (int i = 0; i < fishmaels.Length; i++)
    {
      Fishmael instance = fishmaels[i];
      
      if (instance != null)
        Destroy(instance.gameObject);
    }
  }
}
