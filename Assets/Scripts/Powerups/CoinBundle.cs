using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;

public class CoinBundleData
{
  public int[] visibleCoins;
  public CoinBundleBlueprint blueprint;
}

public class CoinBundle : Powerup
{
  public override ObjectType Type => ObjectType.CoinBundle;

  // While are we making this a powerup ?
  public override PowerupType PowerupType => PowerupType.CoinBundle;

  public int[] visibleCoins;
  public int coinAmount = 0;
  public Coin[] coins;
  public Coin coinPrefab;
  // public Transform[] coinTransforms;
  public Vector3[] coinPositions; 
  public CoinBundleBlueprint coinBundlesBlueprint;
  public CoinBundleBlueprint defaultBlueprint;

  private int maxCoinCount = 7;
  private ObjectPool<ChunkObject> coinsPool;

  private void Awake()
  {
    coins = new Coin[maxCoinCount];
  }

  private void OnEnable()
  {
    EnableChunkObject();
  }

  private void OnDisable()
  {
    foreach (var coin in coins)
    {
      if (!coin) continue;
      coin.gameObject.SetActive(false);
    } 
  }

  public override void EnableChunkObject()
  {
    base.EnableChunkObject();
  }

  public override void DisableChunkObject()
  {
    base.DisableChunkObject();

    RemoveFromChunk();
    RemoveFromPool();
  }

  public override object GetData()
  { 
    int[] visibleCoinsArr; 
    if (coins.Length == 0 || coins == null)
    {
      visibleCoinsArr = new int[0];
    }
    else
    {
      visibleCoinsArr = coins
        .Select((c, index) => index)
        .Where((i) => coins[i] != null && coins[i].gameObject.activeSelf)
        .ToArray();
    }

    return new CoinBundleData()
    {
      visibleCoins = visibleCoinsArr,
      blueprint = coinBundlesBlueprint,
    };
  }

  public override void LoadInitData(object data)
  {
    CoinBundleVariantDataScriptable variantData = (CoinBundleVariantDataScriptable)data;

    // coinTransforms = coinBundlesBlueprint.positions;
    coinBundlesBlueprint = variantData.coinBundleBlueprint;
    coinPositions = coinBundlesBlueprint.positions.Select(i => i.position).ToArray();
    coinAmount = coinPositions.Length;
    visibleCoins = Enumerable.Range(0, coinAmount).ToArray();

    GetCoins(coinPrefab, maxCoinCount);
    ArrangeCoins();
  }

  public override void LoadData(object data)
  {
    CoinBundleData coinBundleData = (CoinBundleData)data;
    
    visibleCoins = coinBundleData.visibleCoins;
    coinBundlesBlueprint = coinBundleData.blueprint;
    coinPositions = coinBundlesBlueprint.positions.Select(i => i.position).ToArray();
    coinAmount = visibleCoins.Length;

    GetCoins(coinPrefab, maxCoinCount);
    ArrangeCoins();
  }

  public void RemoveFromBundle(int index)
  {
    coins[index].coinBundle = null;
    coins[index] = null;

    coinAmount = Math.Max(coinAmount - 1, 0);

    if (coinAmount == 0) DisableChunkObject();
  }

  private ObjectPool<ChunkObject> GetCoinPool()
  {
    if (coinsPool != null) return coinsPool;
    coinsPool = GetTerrainView().chunkObjectsPools.GetValueOrDefault(ObjectType.Coin).pool;
    
    return coinsPool;
  }

  // Bug index
  private void ArrangeCoins(Action<Coin, int> afterEach = null)
  {
    if (coins == null || coins.Length == 0) return;

    for (int i = 0; i < coinPositions.Length; i++)
    {
      Coin coin = coins[i];
     
      if (!coin || !visibleCoins.Contains(i)) continue;

      coin.gameObject.SetActive(true);
      coin.transform.localPosition = coinPositions[i];

      afterEach?.Invoke(coin , i);
    }
  }

  private void GetCoins(Coin coinPrefab, int maxCount = 7)
  {
    if (coins == null) return;

    for (int i = 0; i < maxCount; i++)
    {
      if (coins[i] == null)
      {
        Coin coin = (Coin)GetCoinPool().Get();
        // Instantiate(coinPrefab, transform.position, Quaternion.identity);

        coin.transform.SetParent(transform);
        coin.transform.localPosition = transform.position;
        coin.gameObject.SetActive(false);

        coin.onCollected = () =>
        {
          if (coin.coinBundle)
          {
            coinAmount = Math.Max(coinAmount - 1, 0);
            if (coinAmount == 0) DisableChunkObject();
          }
        };

        coins[i] = coin;
        coin.BundleSet(this, i);
      }

    }
  }
}
