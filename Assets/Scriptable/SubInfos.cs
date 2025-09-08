using UnityEngine;


public enum ESubType
{
    TriangleBomb,
    Sprinkler,
    Trap,

    Max
}

public enum ESkillType
{
    Sub,
    Special
}


[CreateAssetMenu(fileName = "SubInfo", menuName = "Scriptable Objects/SubInfo")]
public class SubInfos : ScriptableObject
{
    // Sub Upgrade Wave index
    public int[] UpgradeWave;

    // Sub Infos 
    public SubInfo[] SubInfoArr = new SubInfo[(int)ESubType.Max];
}

[System.Serializable]
public struct SubInfo : ICardViewInfo
{
    public static readonly string COOLTIME_KEY = "SUB_COOLTIME_KEY";
    public static readonly string COUNT_KEY = "SUB_COUNT_KEY";

    public ESubType SubType;
    public Sprite IconSprite;

    public string Name;
    public string Desc;
    public SkillUpgradeData[] UpgradeData;
    public int[] UpgradeCountArr;

    public float Cooltime;
    public float Damage;
    public float Size;
    public int Count;
    public bool IsUseCount;
    public float SenseSize;
    public float Delay;

    public string GetName => Name;
    public string GetDesc => Desc;
    public Sprite GetIconSprite => IconSprite;

    public SkillUpgradeData[] GetUpgradeData => UpgradeData;
    public int[] GetUpgradeCountArr => UpgradeCountArr;

    public void OnClickFunc()
    {
        // 선택 시 행동
        UpgradeCountArr = new int[UpgradeData.Length];
        var args = new PlayerNotiArgs(this);
        ObserverCenter.Instance.SendNotification(PlayerController.SUB_SELECT_KEY, args);
    }

    public void Upgrade(int index)
    {
        UpgradeCountArr[index]++;

        switch (SubType)
        {
            case ESubType.TriangleBomb: TriangleBombUpgrade(index); break;
            case ESubType.Sprinkler: SprinklerUpgrade(index); break;
            case ESubType.Trap: TrapUpgrade(index); break;
        }
    }

    private void TriangleBombUpgrade(int index)
    {
        switch (index)
        {
            case 0: CooltimeDecrease(UpgradeData[index].Value); break;
            case 1: SizeIncrease(UpgradeData[index].Value); break;
            case 2: DelayDecrease(UpgradeData[index].Value); break;
        }
    }
    private void SprinklerUpgrade(int index)
    {
        switch (index)
        {
            case 0: CountIncrease((int)UpgradeData[index].Value); break;
            case 1: SizeIncrease(UpgradeData[index].Value); break;
            case 2: DelayDecrease(UpgradeData[index].Value); break;
        }
    }
    private void TrapUpgrade(int index)
    {
        switch (index)
        {
            case 0: CountIncrease((int)UpgradeData[index].Value); break;
            case 1: CooltimeDecrease(UpgradeData[index].Value); break;
            case 2: SizeIncrease(UpgradeData[index].Value); break;
        }
    }

    // Upgrade Funcs
    private void CooltimeDecrease(float value)
    {
        Cooltime -= value;
        if (Cooltime < 0) { Cooltime = 0; }
    }
    private void DamageIncrease(float value)
    {
        Damage += value;
    }
    private void SizeIncrease(float value)
    {
        Size += value;
    }
    private void CountIncrease(int value)
    {
        Count += value;
    }
    private void SenseSizeIncrease(float value)
    {
        SenseSize += value;
    }
    private void DelayDecrease(float value)
    {
        Delay -= value;
        if (Delay < 0) { Delay = 0; }
    }
}

[System.Serializable]
public class SkillUpgradeData : ICardViewInfo
{
    public int Index;
    public float Value;
    public string Name;
    public string Desc;
    public Sprite IconSprite;

    public ESkillType SkillType;

    public int MaxCount;

    public string GetName => Name;
    public string GetDesc => string.Format(Desc, Value);
    public Sprite GetIconSprite => IconSprite;

    public string GetMaxCooltimeKey => throw new System.NotImplementedException();
    public string GetCooltimeKey => throw new System.NotImplementedException();
    public string GetCountKey => throw new System.NotImplementedException();

    public SkillUpgradeData[] GetUpgradeData => null;
    public int[] GetUpgradeCountArr => null;

    public void OnClickFunc()
    {
        // 선택 시 행동
        var args = new PlayerNotiArgs(SkillType, Index);
        ObserverCenter.Instance.SendNotification(PlayerController.SKILL_UPGRADE_KEY, args);
    }
}