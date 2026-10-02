using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class GameManager : MonoBehaviour, IObserverableSubject
{
  public Dictionary<int, ItemScriptable> items = new();

  [Header("Attributes")]
  public int difficulty = 0;
  public bool gameStart = false;
  public bool gameEnded = false;
  public bool gamePaused = false;
  public int reviveCount = 1;
  public int doubleCoinCount = 1;

  [Header("Objects")]
  public Player player;
  public SkillsSet skillsSet;
  public Shop shop;
  public Profile profle;
  public Shredder removalShredder;
  public Aquarium aquarium;

  [Header("Skill Prefabs")]
  public EMPFieldRange EMPFieldRangePrefab;
  public RocketJammerField RocketJammerFieldPrefab;
  public Fishmael fishmaelPrefab;
  public Shotgun superShotgunPrefab;

  [Header("UI")]
  [SerializeField] private TMP_InputField fishmaelSpawncountInputField;
  
  [Header("Skill Addons")]
  public GameObject coinCoffer;
  public bool dealDamageWithShotgun = false;
  public bool doubleCoinWhenCollect = false;
  public bool gainCoinWhenDestroy = false;
  public bool gainHeartWhenDestroy = false;
  public bool spikeShieldChance = false;
  public float heartOnDestroyChance = 0;
  public int fishmaelCounts = 1;

  [Header("Chunk Difficulty")]
  public int chunkDifficulty = 0;
  public ChunkDifficultyScriptable chunkDifficultyScriptable;
  
  [Header("Rockets Spawner Difficulty")]
  public int rocketsSpawnerDifficulty = 0;
  public RocketsSpawnerDifficultyScriptable rocketsSpawnerDifficultyScriptable;

  [Header("Rocket Difficulty")]
  public int rocketDifficulty = 0;
  public RocketDifficultyScriptable rocketDifficultyScriptable;

  [Header("Challenge Difficulty")]
  public int challengeDifficulty = 0;
  public ChallengeDifficultyScriptable challengeDifficultyScriptable;

  [Header("Shredder Difficulty")]
  public int shredderDifficulty = 0;
  public ShredderDifficultyScriptable shredderDifficultyScriptable;

  [Header("Seeker Difficulty")]
  public int seekerDifficulty = 0;
  public SeekerDifficultyScriptable seekerDifficultyScriptable;


  [Header("Managers")]
  public ChunkObjectsManagerScriptable chunkObjectsManager;
  public NPCManagerScriptable NPCManager;
  public ChunkSpritesManagerScriptable chunkSpritesManager;
  public CustomChunksManagerScriptable customChunkManager;

  [Header("Misc")]
  public Transform rotationConstraint;

  private int difficultyIncreaseRate = 15;
  private ChunkDifficulty[] chunkDifficulties;
  private int rocketsSpawnerDifficultyIncreaseRate = 30;
  private RocketsSpawnerDifficulty[] rocketsSpawnerDifficulties;
  private int rocketDifficultyIncreaseRate = 15;
  private RocketDifficulty[] rocketDifficulties;
  private int challengeDifficultyIncreaseRate = 15;
  private ChallengeDifficulty[] challengeDifficulties;
  private int shredderDifficultyIncreaseRate = 15;
  private ShredderDifficulty[] shredderDifficulties;
  private int seekerDifficultyIncreaseRate = 15;
  private SeekerDifficulty[] seekerDifficulties;
  
  private int mCoin = 0;
  private double mHeightLatest = 0;
  private int mBalance = 0;
  private double mHeightRecord = 0;

  public int Balance
  {
     get 
    { 
      return mBalance; 
    }
    set 
    { 
      if (value < 0) 
      {
        throw new ArgumentException("Balance cannot be negative.");
      }
      mBalance = value; 
    }
  }

  public double HeightRecord
  {
    get 
    { 
      return mHeightRecord; 
    }
    set 
    { 
      if (value < 0) 
      {
        throw new ArgumentException("Height cannot be negative.");
      }
      mHeightLatest = value; 
    }
  }

  private Transform playerTransform;
  private TerrainView terrainView;
  private UIManager uiManager;
  private ObjectsCleaningManager cleaningManager;
  private MusicManager musicManager;
  private SoundMixerManager soundMixerManager;

  private List<IObserver> observers = new List<IObserver>();

  private static GameManager instance;

  public static GameManager Instance
  {
    get
    {
      if (instance == null)
      {
        instance = FindAnyObjectByType<GameManager>();

        if (instance == null)
        {
          GameObject go = new GameObject(typeof(GameManager).Name);
          instance = go.AddComponent<GameManager>();
        }
      }
      return instance;
    }
  }

  void Awake()
  {
    uiManager = GetComponent<UIManager>();
    terrainView = GetComponent<TerrainView>();
    cleaningManager = GetComponent<ObjectsCleaningManager>();
    musicManager = GetComponent<MusicManager>();
    soundMixerManager = GetComponent<SoundMixerManager>();

    terrainView.onAbsoluteIndicesChange += UpdateDifficulty;

    difficultyIncreaseRate = chunkDifficultyScriptable.difficultyIncreaseRate;  
    chunkDifficulties = chunkDifficultyScriptable.chunkDifficulties;
  
    rocketsSpawnerDifficultyIncreaseRate = rocketsSpawnerDifficultyScriptable.rocketsSpawnerDifficultyIncreaseRate;
    rocketsSpawnerDifficulties = rocketsSpawnerDifficultyScriptable.rocketsSpawnerDifficulties;

    rocketDifficultyIncreaseRate = rocketDifficultyScriptable.rocketDifficultyIncreaseRate;
    rocketDifficulties = rocketDifficultyScriptable.rocketDifficulties;

    challengeDifficultyIncreaseRate = challengeDifficultyScriptable.challengeDifficultyIncreaseRate;
    challengeDifficulties = challengeDifficultyScriptable.challengeDifficulties;

    shredderDifficultyIncreaseRate = shredderDifficultyScriptable.shredderDifficultyIncreaseRate;
    shredderDifficulties = shredderDifficultyScriptable.shredderDifficulties;

    seekerDifficultyIncreaseRate = seekerDifficultyScriptable.seekerDifficultyIncreaseRate;
    seekerDifficulties = seekerDifficultyScriptable.seekerDifficulties;

    LoadResources();
  }

  void Start()
  {
    player = Player.GetPlayers()[0];
    playerTransform = player.transform;

    skillsSet = player.GetComponent<SkillsSet>();

    soundMixerManager.InitVolumeSet();

    // Setting
    fishmaelCounts = GetOrDefaultInt("fishmaelCounts", 1);
    fishmaelSpawncountInputField.text = fishmaelCounts.ToString();

    LoadGame();
  }

  public RocketsSpawnerDifficulty GetRocketsSpawnerDifficulty()
  {
    int difIndex = Mathf.Min(difficulty / rocketsSpawnerDifficultyIncreaseRate, rocketsSpawnerDifficulties.Length - 1);
    rocketsSpawnerDifficulty = difIndex;

    return rocketsSpawnerDifficulties[difIndex];
  }

  public ChunkDifficulty GetChunkDifficulty()
  {
    int difIndex = Mathf.Min(difficulty / difficultyIncreaseRate, chunkDifficulties.Length - 1);
    chunkDifficulty = difIndex;

    return chunkDifficulties[difIndex];
  }

  public RocketDifficulty GetRocketDifficulty()
  {
    int difIndex = Mathf.Min(difficulty / rocketDifficultyIncreaseRate, rocketDifficulties.Length - 1);
    rocketDifficulty = difIndex;

    return rocketDifficulties[difIndex];
  }

  public ChallengeDifficulty GetChallengeDifficulty()
  {
    int difIndex = Mathf.Min(difficulty / challengeDifficultyIncreaseRate, challengeDifficulties.Length - 1);
    challengeDifficulty = difIndex;

    return challengeDifficulties[difIndex];
  }

  public ShredderDifficulty GetShredderDifficulty()
  {
    int difIndex = Mathf.Min(difficulty / shredderDifficultyIncreaseRate, shredderDifficulties.Length - 1);
    shredderDifficulty = difIndex;

    return shredderDifficulties[difIndex];
  }

  
  public SeekerDifficulty GetSeekerDifficulty()
  {
    int difIndex = Mathf.Min(difficulty / seekerDifficultyIncreaseRate, seekerDifficulties.Length - 1);
    seekerDifficulty = difIndex;

    return seekerDifficulties[difIndex];
  }

  public void PauseGame()
  {
    uiManager.pauseScreen.SetActive(true);
    player.DisablePlayerInput();

    Time.timeScale = 0f;
    gamePaused = true;

    musicManager.ChangeVolume(0.1f);

    Notify();
  }

  public void UnPauseGame()
  { 
    Time.timeScale = 1f;
    gamePaused = false;
    
    // Do this so button animation can play (Stupid way)
    StartCoroutine(UnPauseGameCoroutine());

    musicManager.ChangeVolume(1f,
      fadeEnable: true, fadeIn: true, fadeDuraion: 2f
    );

    Notify();
  }

  public void SaveGame()
  {
    SaveManager.Save();
    Notify();
  }

  public void LoadResources()
  {
    items = Resources.LoadAll<ItemScriptable>("Items/").ToDictionary((item) => item.id);
  }

  public void LoadGame()
  {
    SaveManager.Load();
    Notify();
  }

  public void ClearData()
  {
    SaveManager.Delete();
    Notify();
  }

  public void Cheat()
  {
    SaveManager.Cheat();
    Notify();
  }

  private IEnumerator UnPauseGameCoroutine()
  {
    yield return new WaitForSeconds(0.1f);
    
    player.EnablePlayerInput();
    uiManager.pauseScreen.SetActive(false);
  }

  public void StartGame()
  {
    if (gameEnded || gamePaused) return;

    gameStart = true;
    gameEnded = false;

    removalShredder.autoMove = true;
    aquarium.Explode(player.gameObject);

    skillsSet.ActivateAllSkills();

    uiManager.StartGame();

    musicManager.Play("Platforming", 
      delay: 0.7f, startVolume: 0f,
      fadeEnable: true, fadeIn: true, targetVolume: 1f, fadeDuraion: 2f
    );

    Notify();
  }

  public void DoubleCoin()
  {
    ChangeCoinCount(mCoin);
    uiManager.UpdateEndStats();

    doubleCoinCount -= 1;
    
    SaveGame();
  }

  public void RevivePlayer()
  {
    Debug.Log("General: Player revived");

    gameStart = true;
    gameEnded = false;

    player.TempReset();

    skillsSet.ActivateAllSkills();

    uiManager.Reset();
    uiManager.StartGame();

    removalShredder.autoMove = true;

    musicManager.Play("Platforming", 
      delay: 0.7f, startVolume: 0f,
      fadeEnable: true, fadeIn: true, targetVolume: 1f, fadeDuraion: 2f
    );

    reviveCount -= 1;

    SaveGame();
  }

  public void SetFishmaelCount(string valueString)
  {
    if (int.TryParse(valueString, out int intValue))
    {
      if (intValue <= 1)
      {
        fishmaelSpawncountInputField.text = "1";
        fishmaelCounts = 1;
      } 
      else if (intValue >= 99)
      {
        fishmaelSpawncountInputField.text = "99";
        fishmaelCounts = 99;
      }
      else
      {
        fishmaelCounts = intValue;
      }
    }
    else
    {
      fishmaelSpawncountInputField.text = "1";
      fishmaelCounts = 1;
    }

    PlayerPrefs.SetInt("fishmaelCounts", fishmaelCounts);
  }

  public void KillPlayer()
  {
    if (player.TryGetComponent(out ShieldComponent shieldComponent))
      shieldComponent.SetShield(0);

    if (player.TryGetComponent(out HealthComponent healthComponent))
      healthComponent.AffectHealth(-healthComponent.maxHealth, ignoreInvulnerbility: true, ignoreShield: true);
  }

  public void ResetGame()
  {
    Debug.Log("General: Game reset");

    gameStart = false;
    gameEnded = false;

    mCoin = 0;
    mHeightLatest = 0f;
    difficulty = 0;

    doubleCoinCount = 1;
    reviveCount = 1;

    cleaningManager.Clean();
    
    player.Reset();
    terrainView.Reset();
    removalShredder.Reset();
    aquarium.Reset();

    uiManager.Reset();

    SoundFXManager.instance.Reset();

    skillsSet.DeactivateAllSkills();

    musicManager.Play("Lobby",
      startVolume: 0f, 
      fadeEnable: true, fadeIn: true, targetVolume: 0.8f, fadeDuraion: 2f
    );

    LoadGame();

    Notify();
  }

  public void EndGame()
  {
    gameStart = false;
    gameEnded = true;
    removalShredder.autoMove = false;
    
    StartCoroutine(Deplay(() => uiManager.EndGame(), deplayTime: 1f));
    
    musicManager.ChangeVolume(0.1f,
      fadeEnable: true, fadeIn: true, fadeDuraion: 2f
    );

    skillsSet.DeactivateAllSkills();

    SaveGame();

    Notify();
  }

  public void QuitGame()
  {
    SaveGame();
  }

  public void ChangeCoinCount(int change)
  {
    mCoin += change;
  }

  public int GetCoinCount()
  {
    return mCoin;
  }

  public double GetHeightCount()
  {
    mHeightLatest = playerTransform.position.y + terrainView.heightLoopMultiplier * (12 * 8325); // WARNING: lazy if have time refactor this shit
    return mHeightLatest;
  }

  public void HealthObserver(int health)
  {
    uiManager.SetHealth(health);
    if (health == 0)
    {
      EndGame();
    }
  }

  public void ShieldObserver(int count)
  {
    uiManager.SetShield(count);
  }

  public void Attach(IObserver observer)
  {
    observers.Add(observer);
  }

  public void Detach(IObserver observer)
  {
    observers.Remove(observer);
  }

  public void Notify()
  {
    foreach (var observer in observers)
    {
      observer.ObserserUpdate(this);
    }
  }

  private void UpdateDifficulty(int2 indices)
  {
    // NOTE: should I put notify along with get difficulties here ?
    difficulty = Mathf.Max(difficulty, indices.y);
  }

  private IEnumerator Deplay(Action action, float deplayTime = 1f)
  {
    float elapsedTime = 0f;
    
    while (elapsedTime < deplayTime)
    {
      elapsedTime += Time.deltaTime;
      yield return null;
    }

    action?.Invoke();
  }

  private int GetOrDefaultInt(string key, int defaultValue)
  {
    if (PlayerPrefs.HasKey(key))
    {
      int value = PlayerPrefs.GetInt(key);
      return value;
    }
    
    return defaultValue;
  }
}
