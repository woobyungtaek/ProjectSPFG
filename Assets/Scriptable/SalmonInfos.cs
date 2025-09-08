using UnityEngine;

[CreateAssetMenu(fileName = "SalmonInfos", menuName = "Scriptable Objects/SalmonInfos")]
public class SalmonInfos : ScriptableObject
{
    public SalmonInfo[] SalmonInfoArr = new SalmonInfo[3];
}

[System.Serializable]
public struct SalmonInfo
{
    public float MoveSpeed;
    public float RecognitionRange;
    public float InkSize;
    public float DieInkSize;
    public float HitboxRadius;

    public Vector2 Att_Offset;
    public Vector2 Att_Size;
    
    public float HP;
    public float Damage;

    public AnimatorOverrideController AniController;

    public int Score;
    public int EggCount;
}