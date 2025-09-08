using System.Collections.Generic;
using UnityEngine;

public class PlayRecordManager : SceneSingleton<PlayRecordManager>
{
    public static readonly string SCORE_KEY = "SCORE_KEY";
    public static readonly string EGG_COUNT_KEY = "EGG_COUNT_KEY";

    private int[] mUpgradeCountArr = new int[(int)EUpgreadeType.Max];

    private int[] mShopProductBuyArr = new int[(int)EShopProductType.Max];

    [SerializeField] private List<EUpgreadeType> mRemainUpgradeList = new List<EUpgreadeType>();

    // Score
    private MVC_Data<int> mTotalScore = new MVC_Data<int>(SCORE_KEY);
    public int TotalScore
    {
        get => mTotalScore.Value;
        set
        {
            mTotalScore.Value = value;
        }
    }

    // Egg
    private MVC_Data<int> mEggCount = new MVC_Data<int>(EGG_COUNT_KEY);
    public int EggCount
    {
        get => mEggCount.Value;
        set => mEggCount.Value = value;
    }
    public bool IsSufficientEgg(int price)
    {
        return (EggCount - price) >= 0;
    }
    public bool ConsumeEgg(int price)
    {
        if (IsSufficientEgg(price))
        {
            EggCount -= price;
            return true;
        }
        return false;
    }


    public void ClearPlayRecord()
    {
        TotalScore = 0;
        EggCount = 0;
        for (int index = 0; index < (int)EUpgreadeType.Max; ++index)
        {
            mUpgradeCountArr[index] = 0;
        }
        for (int index = 0; index < (int)EShopProductType.Max; ++index)
        {
            mShopProductBuyArr[index] = 0;
        }

        mRemainUpgradeList.Clear();
        for (int index = 0; index < (int)EUpgreadeType.Max; ++index)
        {
            mRemainUpgradeList.Add((EUpgreadeType)index);
        }
    }

    public int GetCountByShopProductType(EShopProductType type)
    {
        return mShopProductBuyArr[(int)type];
    }
    public void IncreaseCountByShopProductCount(EShopProductType type)
    {
        mShopProductBuyArr[(int)type] += 1;
    }

    public void IncreaseCountByUpgradeCount(UpgradeInfo info)
    {
        mUpgradeCountArr[(int)info.UpgradeType] += 1;

        if(mUpgradeCountArr[(int)info.UpgradeType] >= info.MaxLevel)
        {
            mRemainUpgradeList.Remove(info.UpgradeType);
        }
    }

    public void CreateRandomUpgradeList(int cardCount, ref List<EUpgreadeType> upgradeList)
    {
        upgradeList.Clear();
        if (mRemainUpgradeList.Count <= 0) { return; }
        for (int cnt = 0; cnt < cardCount; ++cnt)
        {
            int randIndex = Random.Range(0, mRemainUpgradeList.Count);
            upgradeList.Add(mRemainUpgradeList[randIndex]);
        }
    }
}
