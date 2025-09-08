using UnityEngine;

public enum ESpecialType
{
    MultiMissile,
    Shark,
    Megaphone,

    Max
}

[CreateAssetMenu(fileName = "SpecialInfo", menuName = "Scriptable Objects/SpecialInfo")]
public class SpecialInfos : ScriptableObject
{
    // Special Upgrade Wave Index
    public int[] UpgradeWave;

    // Special Infos
    public SpecialInfo[] SpecialInfoArr = new SpecialInfo[(int)ESpecialType.Max];
}

[System.Serializable]
public struct SpecialInfo : ICardViewInfo
{
    public static readonly string COOLTIME_KEY = "SPECIAL_COOLTIME_KEY";
    public static readonly string COUNT_KEY = "SPECIAL_COUNT_KEY";

    public ESpecialType SpecialType;
    public Sprite IconSprite;

    public string Name;
    public string Desc;
    public SkillUpgradeData[] UpgradeData;
    public int[] UpgradeCountArr;

    public float Cooltime;
    public float Damage;
    public float Duration;
    public float Size;
    public float Radius;
    public int Count;
    public bool IsUseCount;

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
        ObserverCenter.Instance.SendNotification(PlayerController.SPECIAL_SELECT_KEY, args);
    }

    public void Upgrade(int index)
    {
        UpgradeCountArr[index]++;

        switch (SpecialType)
        {
            case ESpecialType.MultiMissile: MultiMissileUpgrade(index); break;
            case ESpecialType.Shark: SharkUpgrade(index); break;
            case ESpecialType.Megaphone: MegaphoneUpgrade(index); break;
        }
    }
    private void MultiMissileUpgrade(int index)
    {
        switch (index)
        {
            case 0: CooltimeDecrease(UpgradeData[index].Value); break;
            case 1: RadiusIncrease(UpgradeData[index].Value); break;
            case 2: CountIncrease((int)UpgradeData[index].Value); break;
        }
    }
    private void SharkUpgrade(int index)
    {
        switch (index)
        {
            case 0: CooltimeDecrease(UpgradeData[index].Value); break;
            case 1: SizeIncrease(UpgradeData[index].Value); RadiusIncrease(UpgradeData[index].Value); break;
            case 2: DamageIncrease(UpgradeData[index].Value); break;
        }
    }
    private void MegaphoneUpgrade(int index)
    {
        switch (index)
        {
            case 0: CountIncrease((int)UpgradeData[index].Value); break;
            case 1: CooltimeDecrease(UpgradeData[index].Value); break;
            case 2: RadiusIncrease(UpgradeData[index].Value); break;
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
    private void DurationIncrease(float value)
    {
        Duration += value;
    }
    private void SizeIncrease(float value)
    {
        Size += value;
    }
    private void RadiusIncrease(float value)
    {
        Radius += value;
    }
    private void CountIncrease(int value)
    {
        Count += value;
    }

}