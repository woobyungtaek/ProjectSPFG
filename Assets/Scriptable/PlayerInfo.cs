using UnityEngine;

[CreateAssetMenu(fileName = "PlayerInfo", menuName = "Scriptable Objects/PlayerInfo")]
public class PlayerInfo : ScriptableObject
{
    public PlayerInfoData PlayerData;
}
[System.Serializable]
public struct PlayerInfoData 
{
    [Header("Player")]
    public float MaxHP;
    public Color32 InkColor;

    [Header("InkRecharge")]
    public float InkRecharge_Normal;
    public float InkRecharge_Dive;
    public float MaxInk;

    [Header("Move Speed")]
    public float MoveSpd_Walk;
    public float MoveSpd_Fire;
    public float MoveSpd_Slow;
    public float MoveSpd_Inkling;
    public float MoveSpd_InklingDive;

    [Header("Weapon Info")]
    public float WeaponRange_Min;
    public float WeaponRange_Max;
    public float InkUsage_Main;
    public float BulletSpd;
    public float BulletDmg;
    public float FireCooltime;
    public float SpreadAngle;
    public float BulletInkSize;

    [Header("ETC")]
    public float HitFlagTime;
    public float EggGetRange;
}