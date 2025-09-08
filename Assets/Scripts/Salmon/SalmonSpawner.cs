using UnityEngine;

using Cysharp.Threading.Tasks;
using System.Threading;
using WBTWeen;

public class SalmonSpawner : MonoBehaviour
{
    private static readonly string OPEN_STATE_KEY = "IsOpen";

    public static int MaxCount;
    public static int CurrentCount;
    public static bool IsPossible
    {
        get => (CurrentCount < MaxCount) && (MaxCount - CurrentCount >= 5);
    }

    public static Transform PlayerTRS;
    public static SalmonInfo[] SalmonInfoArr;
    public static MonsterBase SalmonPrefab;

    [SerializeField] private Animator mAnimator;

    private CancellationTokenSource mSpwanCTS;

    private SpawnPatternInfo mCurrentInfo;

    private void Start()
    {
        ObserverCenter.Instance.AddObserver(ReturnByNoti, GameManager.WAVE_END_KEY);
    }
    private void ReturnByNoti(Notification noti)
    {
        // Close State
        CTSManager.Cancel(mSpwanCTS);
        GameObjectPool.ReturnObject(gameObject);
    }
    public void Init(SpawnPatternInfo patternInfo)
    {
        mCurrentInfo = patternInfo;
        mSpwanCTS = CTSManager.CancelAndReset(mSpwanCTS);
        SpwanTask().Forget();
    }

    private void CreateSalmon()
    {
        AudioManager.Instance.PlayOneShotSFX(ESFXClip.SalmonCreate, transform);
        var inst = GameObjectPool.Instantiate<MonsterBase>(SalmonPrefab.gameObject);
        inst.transform.position = transform.position;

        inst.Init(PlayerTRS, SalmonInfoArr[GetSalmonIndex()]);
    }

    private int GetSalmonIndex()
    {
        float rndValue = Random.Range(0f, 1f);

        for (int index = 0; index < mCurrentInfo.RandomRateArr.Length; ++index)
        {
            if (rndValue > mCurrentInfo.RandomRateArr[index]) { continue; }
            return index;
        }
        return 0;
    }

    private async UniTask SpwanTask()
    {
        for (int cnt = 0; cnt < 5; ++cnt)
        {
            // 생성
            CreateSalmon();
            mAnimator.SetTrigger(OPEN_STATE_KEY);

            // 대기
            await UniTask.WaitForSeconds(mCurrentInfo.SpawnDelay, cancellationToken: mSpwanCTS.Token);
        }

        GameObjectPool.ReturnObject(gameObject);
    }
}
