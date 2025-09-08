using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpwanerInfos", menuName = "Scriptable Objects/SpwanerInfos")]
public class SpawnerInfos : ScriptableObject
{
    public AnimationCurve[] SalmonRateCurve = new AnimationCurve[3];
}

[System.Serializable]
public class SpawnPatternInfo
{
    public float SpawnDelay = 0.5f;
    public float[] RandomRateArr = new float[3];
}