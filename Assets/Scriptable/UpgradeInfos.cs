using System.Collections.Generic;
using UnityEngine;

public enum EUpgreadeType
{
    SpeedWalk,
    SpeedInkling,
    InkRegist,

    BulletSpread,

    InkChargeSpeed,
    InkConsumeValue,

    BulletDamage,
    BulletInkSize,

    MaxHP,

    RapidSpeed,
    EggGetRange,

    Max
}
    [CreateAssetMenu(fileName = "UpgradeInfos", menuName = "Scriptable Objects/UpgradeInfos")]
public class UpgradeInfos : ScriptableObject
{
    public List<UpgradeInfo> UpgradeInfoList = new List<UpgradeInfo>();
}

[System.Serializable]
public struct UpgradeInfo : ICardViewInfo
{
    public EUpgreadeType UpgradeType;
    public string Name;
    public string Desc;
    public Sprite IconSprite;

    public int MaxLevel;
    public float IncreaseValue;
    public float MinValue;

    string ICardViewInfo.GetName => Name;
    string ICardViewInfo.GetDesc => string.Format(Desc, IncreaseValue);
    Sprite ICardViewInfo.GetIconSprite => IconSprite;
    public SkillUpgradeData[] GetUpgradeData => null;
    public int[] GetUpgradeCountArr => null;

    public void OnClickFunc()
    {
        PlayRecordManager.Instance.IncreaseCountByUpgradeCount(this);
        var args = new PlayerNotiArgs(this);
        ObserverCenter.Instance.SendNotification(PlayerController.STAT_UPGRADE_KEY, args);
    }
}