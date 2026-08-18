using System;
using System.Linq;
using UnityEngine;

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

  public Coin[] coins;
  public Coin coinPrefab;
  public Transform[] coinTransforms;
  public int[] visibleCoins;
  public CoinBundleBlueprint coinBundlesBlueprint;
  public CoinBundleBlueprint defaultBlueprint;

  private int coinAmount = 0;

  void OnEnable()
  {
    EnableChunkObject();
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
    if (coins.Length == 0 || coins == null || coins.Length < coinTransforms.Length)
    {
      visibleCoinsArr = new int[0];
    }
    else
    {
      visibleCoinsArr = coinTransforms.Select((c, index) => index).Where((i) => coins[i].gameObject.activeSelf).ToArray();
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

    coinBundlesBlueprint = variantData.coinBundleBlueprint;
    coinTransforms = coinBundlesBlueprint.positions;
    coinAmount = coinTransforms.Length;

    if (coins.Length == 0)
    {
      GetCoins(coinPrefab);
    }

    if (coins.Length > 0)
    {
      ArrangeCoins(coins);
    }
  }

  public override void LoadData(object data)
  {
    CoinBundleData coinBundleData = (CoinBundleData)data;
    
    visibleCoins = coinBundleData.visibleCoins;
    coinBundlesBlueprint = coinBundleData.blueprint;
    coinTransforms = coinBundlesBlueprint.positions;
    coinAmount = coinTransforms.Length;

    ArrangeCoins(coins, afterEach: (coin, index) =>
    {
      if (!visibleCoins.Contains(index))
      {
        coin.gameObject.SetActive(false);
      }
    });
  }

  // Bug index
  private void ArrangeCoins(Coin[] coins, Action<Coin, int> afterEach = null)
  {
    if (coins == null || coins.Length == 0 || coins.Length < coinTransforms.Length) return;
    
    foreach (var coin in coins)
    {
      coin.gameObject.SetActive(false);
      coin.transform.localPosition = transform.position;
    }
    
    for (int i = 0; i < coinTransforms.Length; i++)
    {
      Coin coin = coins[i];
      
      coin.gameObject.SetActive(true);
      coin.transform.localPosition = coinTransforms[i].position;

      afterEach?.Invoke(coin , i);
    }
  }

  private void GetCoins(Coin coinPrefab, int maxCount = 7)
  {
    coins = new Coin[maxCount];

    for (int i = 0; i < maxCount; i++)
    {
      Coin coin = Instantiate(coinPrefab, transform.position, Quaternion.identity);
      coin.transform.parent = transform;
      coin.transform.localPosition = transform.position;
      coin.gameObject.SetActive(false);

      coin.onCollected = () =>
      {
        coinAmount = Math.Max(coinAmount - 1, 0);

        if (coinAmount == 0) DisableChunkObject();
      };

      coins[i] = coin;
    }
  }
}
