using UnityEngine;

using Cysharp.Threading.Tasks;
using System.Threading;
using WBTWeen;
using System.Collections.Generic;

public enum EGameState
{
    BreakTime,
    Wave,
    Shop,
    GameOver,
    Complete
}
public class EGameStateComparer : IEqualityComparer<EGameState>
{
    public bool Equals(EGameState x, EGameState y)
    {
        return x == y;
    }

    public int GetHashCode(EGameState obj)
    {
        return obj.GetHashCode();
    }
}
public class GameManager : SceneSingleton<GameManager>
{
    public static readonly string WAVE_END_KEY = "WAVE_END_KEY";
    public static readonly string PROGRESS_TIME_KEY = "PROGRESS_TIME_KEY";
    public static readonly string WAVE_CHANGE = "WAVE_CHANGE";

    private static readonly string TUTORIAL_VIEW_FLAG_KEY = "TUTORIAL_VIEW_FLAG_KEY";

    private static readonly string TIME_STR_FORMAT_BREAKTIME = "Wave Start in {0:00.00}";
    private static readonly string TIME_STR_FORMAT_WAVE = "{0:00.00}";

    public static readonly int MAX_WAVE = 25;
    public static readonly float BREAKTIME_SEC = 15f;
    public static readonly float WAVE_SEC = 60f;

    public static PlayerInk PlayerInkPrefab => Instance.mPlayerInkPrefab;

    [Header("Game Object")]
    [SerializeField] private ColorChecker mColorChecker;
    [SerializeField] private MeshRenderer mPlane;
    [SerializeField] private MonsterBase mSalmonPrefab;
    [SerializeField] private SalmonSpawner mSalmonSpawnerPrefab;
    [SerializeField] private PlayerController mPlayer;
    [SerializeField] private PlayerInk mPlayerInkPrefab;
    [SerializeField] private Egg mEggPrefab;
    [SerializeField] private Explosion mExplosionPrefab;
    [SerializeField] private Bullet mBulletPrefab;

    [Header("Game Infos")]
    [SerializeField] private PlayerInfo mPlayerInfo;
    [SerializeField] private SalmonInfos mSalmonInfo;
    [SerializeField] private UpgradeInfos mUpgradeInfo;
    [SerializeField] private SpawnerInfos mSpawnerInfo;
    private SpawnPatternInfo mPatternInfo = new SpawnPatternInfo();
    [SerializeField] private SubInfos mSubInfo;
    [SerializeField] private SpecialInfos mSpecialInfo;
    [SerializeField] private AnimationCurve mSalmonCountCurve;
    
    public SubInfo[] GetSubInfoArr => mSubInfo.SubInfoArr;
    public SpecialInfo[] GetSpecialInfoArr => mSpecialInfo.SpecialInfoArr;

    public SubInfo GetSubInfo=> mPlayer.GetSubInfo;
    public SpecialInfo GetSpecialInfo=> mPlayer.GetSpecialInfo;

    [Header("UI")]
    [SerializeField] private PlayerUI mPlayerUI;
    public string HPStr => mPlayerUI.HPStr;

    // Tuto
    private bool bTutoView => PlayerPrefs.HasKey(TUTORIAL_VIEW_FLAG_KEY);

    // Game State
    private EGameState mCurrentState;
    private CancellationTokenSource mCTS;
    private CancellationTokenSource mSpawnCTS;
    private MVC_Data<float> mProgressTime = new MVC_Data<float>(PROGRESS_TIME_KEY);
    private Dictionary<EGameState, Dictionary<EGameState, System.Action>> mStateChangeDict;

    // Wave
    private MVC_Data<int> mCurrentWave = new MVC_Data<int>(WAVE_CHANGE);
    public bool IsOpenSub => mCurrentWave.Value == 2;
    public bool IsOpenSpecial => mCurrentWave.Value == 8;
    public bool IsSubUpgrade
    {
        get
        {
            foreach(var wave in mSubInfo.UpgradeWave)
            {
                if(wave == mCurrentWave.Value)
                {
                    return true;
                }
            }
            
            return false;
        }
    }
    public bool IsSpecialUpgrade
    {
        get
        {
            foreach (var wave in mSpecialInfo.UpgradeWave)
            {
                if (wave == mCurrentWave.Value)
                {
                    return true;
                }
            }
            return false;
        }
    }


    //Audio

    private void Start()
    {
        Random.InitState((int)System.DateTime.Now.Ticks);
        CreateStateChangeDict();
        PlayRecordManager.Instance.ClearPlayRecord();

        mPlayerUI.Init(mPlayerInfo.PlayerData.InkColor);
        mPlayerUI.Clear();

        InitGame();
        mCurrentState = EGameState.BreakTime;
        SceneLoader.LoadEndFunc = StateFunc_BreakTime;

        if(!SceneLoader.IsCreateByLobby)
        {
            StateFunc_BreakTime();
        }
        // StartGame();
        
        if(!bTutoView)
        {
            PlayerPrefs.SetInt(TUTORIAL_VIEW_FLAG_KEY, 1);
            PopupManager.Instance.CreatePopupByName("TutorialPopup");
        }
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            mProgressTime.Value = 0f;
        }
        if (Input.GetKeyDown(KeyCode.G))
        {
            mCurrentWave.Value = 23;
            mProgressTime.Value = 0f;
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            PlayRecordManager.Instance.EggCount += 10;
        }
        if (Input.GetKeyDown(KeyCode.U))
        {
            PlayerPrefs.DeleteKey(TUTORIAL_VIEW_FLAG_KEY);
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (Time.timeScale > 0f)
            {
                //Cursor.visible = true;
                Time.timeScale = 0f;
            }
            else
            {
                //Cursor.visible = false;
                Time.timeScale = 1f;
            }
        }
    }
#endif

    private void StartGame()
    {
        InitGame();
        mCurrentState = EGameState.BreakTime;
        StateFunc_BreakTime();
    }
    private void InitGame()
    {
        mColorChecker.ClearRenderTexture();

        mPlayerUI.Clear();

        mCurrentWave.Value = 0;
        PlayRecordManager.Instance.ClearPlayRecord();

        mPlayer.transform.position = Vector3.zero;
        mPlayer.Clear(mPlayerInfo);
        Sprinkler.InfoData = mPlayerInfo.PlayerData;

        SalmonSpawner.PlayerTRS = mPlayer.transform;
        SalmonSpawner.SalmonInfoArr = mSalmonInfo.SalmonInfoArr;
        SalmonSpawner.SalmonPrefab = mSalmonPrefab;

        mPlane.material.SetColor("_ReplacementColor1", mPlayer.GetPlayerColor);

        Time.timeScale = 1f;
    }

    // State 
    private void CreateStateChangeDict()
    {
        if (mStateChangeDict != null) { return; }

        var comparer = new EGameStateComparer();
        mStateChangeDict = new Dictionary<EGameState, Dictionary<EGameState, System.Action>>(comparer);
        mStateChangeDict.Add(EGameState.BreakTime, new Dictionary<EGameState, System.Action>(comparer));
        mStateChangeDict.Add(EGameState.Wave, new Dictionary<EGameState, System.Action>(comparer));
        mStateChangeDict.Add(EGameState.Shop, new Dictionary<EGameState, System.Action>(comparer));
        mStateChangeDict.Add(EGameState.GameOver, new Dictionary<EGameState, System.Action>(comparer));
        mStateChangeDict.Add(EGameState.Complete, new Dictionary<EGameState, System.Action>(comparer));

        mStateChangeDict[EGameState.BreakTime].Add(EGameState.Wave, StateFunc_Wave);
        mStateChangeDict[EGameState.Wave].Add(EGameState.Shop, StateFunc_Shop);
        mStateChangeDict[EGameState.Wave].Add(EGameState.GameOver, StateFunc_GameOver);
        mStateChangeDict[EGameState.Wave].Add(EGameState.Complete, StateFunc_Complete);
        mStateChangeDict[EGameState.Shop].Add(EGameState.BreakTime, StateFunc_BreakTime);
        mStateChangeDict[EGameState.GameOver].Add(EGameState.BreakTime, StateFunc_Retry);
        mStateChangeDict[EGameState.Complete].Add(EGameState.BreakTime, StateFunc_Retry);
    }

    public void SetGameState(EGameState changeState)
    {
        if (mCurrentState == changeState) { return; }
        if (!mStateChangeDict[mCurrentState].ContainsKey(changeState)) { return; }
        mStateChangeDict[mCurrentState][changeState].Invoke();
        mCurrentState = changeState;
    }
    private void StateFunc_Wave()
    {
        //Cursor.visible = false;
        mPlayer.IsCanUpdate = true;
        mPlayerUI.TimeStrFormat = TIME_STR_FORMAT_WAVE;
        mProgressTime.Value = WAVE_SEC;
        mCTS = CTSManager.CancelAndReset(mCTS);
        WaveTask().Forget();
    }

    private int GetLevelByWave()
    {
        // 0 : 0, 1, 2, 
        // 1 : 3, 4, 5, 6, 7, 8, 9
        // 2 : 10,11,12,13,14,15,16
        // 3 : ~24
        if (mCurrentWave.Value < 3) { return 1; }
        if (mCurrentWave.Value < 10) { return 2; }
        if (mCurrentWave.Value < 17) { return 3; }
        return 4;
    }

    private async UniTask WaveTask()
    {
        mSpawnCTS = CTSManager.CancelAndReset(mSpawnCTS);
        CreateSpawnerTask().Forget();

        while (true)
        {
            mProgressTime.Value -= Time.fixedDeltaTime;
            await UniTask.WaitForFixedUpdate(cancellationToken: mCTS.Token);
            if (mProgressTime.Value <= 0f)
            {
                // 게임상태 변경
                mCurrentWave.Value++;

                if (mCurrentWave.Value < MAX_WAVE)
                {
                    SetGameState(EGameState.Shop);
                }
                else
                {
                    SetGameState(EGameState.Complete);
                }
            }
        }
    }

    private async UniTask CreateSpawnerTask()
    {
        // create rate 
        float progressWaveValue = mCurrentWave.Value / (float)MAX_WAVE;
        float totalRate = 0f;
        for (int index = 0; index < mSpawnerInfo.SalmonRateCurve.Length; ++index)
        {
            totalRate += mSpawnerInfo.SalmonRateCurve[index].Evaluate(progressWaveValue);
        }

        float sum = 0;
        for (int index = 0; index < mSpawnerInfo.SalmonRateCurve.Length; ++index)
        {

            sum += mSpawnerInfo.SalmonRateCurve[index].Evaluate(progressWaveValue) / totalRate;
            mPatternInfo.RandomRateArr[index] = sum;
        }

        // Max Salmon Count
        SalmonSpawner.MaxCount = (GetLevelByWave() * 5) + (int)(mSalmonCountCurve.Evaluate((float)mCurrentWave.Value / MAX_WAVE) * 10);
        SalmonSpawner.CurrentCount = 0;

#if UNITY_EDITOR
        Debug.Log(SalmonSpawner.MaxCount);
#endif

        while (true)
        {
            // Count Check
            if (!SalmonSpawner.IsPossible)
            {
                await UniTask.WaitForSeconds(1f, cancellationToken: mSpawnCTS.Token);
                continue;
            }

            // Position Create
            float size = ColorChecker.MapSize.x - 1f;
            float rndX = Random.Range(-1f, 1f);
            float rndY = Random.Range(-1f, 1f);
            Vector3 dir = new Vector3(rndX, rndY, 0f).normalized * 4.5f;
            Vector3 pos = dir + mPlayer.transform.position;
            if (pos.x > ColorChecker.MapSize.x || pos.x < -ColorChecker.MapSize.x)
            {
                dir.x *= -1;
                pos = dir + mPlayer.transform.position;
            }
            if (pos.y > ColorChecker.MapSize.y || pos.y < -ColorChecker.MapSize.y)
            {
                dir.y *= -1;
                pos = dir + mPlayer.transform.position;
            }

            // Create Spawner 
            var inst = GameObjectPool.Instantiate<SalmonSpawner>(mSalmonSpawnerPrefab.gameObject);
            inst.transform.position = pos;
            inst.Init(mPatternInfo);
            await UniTask.WaitForSeconds(1f, cancellationToken: mSpawnCTS.Token);
        }
    }

    private void StateFunc_Shop()
    {
        //Cursor.visible = true;
        AudioManager.Instance.PlayBGM(0, true, 0.5f, 3f);
        ObserverCenter.Instance.SendNotification(WAVE_END_KEY);
        mPlayer.WaveEnd();
        CTSManager.Cancel(mCTS);
        CTSManager.Cancel(mSpawnCTS);
        PopupManager.Instance.CreatePopupByName("ShopPopup");

    }
    private void StateFunc_GameOver()
    {
        //Cursor.visible = true;
        ObserverCenter.Instance.SendNotification(WAVE_END_KEY);
        mPlayer.WaveEnd();
        CTSManager.Cancel(mCTS);
        CTSManager.Cancel(mSpawnCTS);
        PopupManager.Instance.CreatePopupByName("GameOverPopup");
    }
    private void StateFunc_Complete()
    {
        //Cursor.visible = true;
        ObserverCenter.Instance.SendNotification(WAVE_END_KEY);
        mPlayer.WaveEnd();
        CTSManager.Cancel(mCTS);
        CTSManager.Cancel(mSpawnCTS);
        PopupManager.Instance.CreatePopupByName("CompletePopup");
    }
    private void StateFunc_BreakTime()
    {
        //Cursor.visible = false;
        AudioManager.Instance.StopBGM(false, 3f);
        mPlayer.IsCanUpdate = true;
        mPlayer.FullChargeInk();
        mPlayer.SkillInitAtBreakTime();
        mPlayerUI.TimeStrFormat = TIME_STR_FORMAT_BREAKTIME;
        mProgressTime.Value = BREAKTIME_SEC;
        mCTS = CTSManager.CancelAndReset(mCTS);
        BreakTimeTask().Forget();
    }
    private async UniTask BreakTimeTask()
    {
        while (true)
        {
            mProgressTime.Value -= Time.fixedDeltaTime;
            await UniTask.WaitForFixedUpdate(cancellationToken: mCTS.Token);
            if (mProgressTime.Value <= 0f)
            {
                SetGameState(EGameState.Wave);
                break;
            }
        }
    }

    private void StateFunc_Retry()
    {
        StartGame();
    }


    //Create explosion
    public void CreateExplosion(Vector3 worldPos, float size, float damage)
    {
        var instExplosion = GameObjectPool.Instantiate<Explosion>(mExplosionPrefab.gameObject);
        instExplosion.transform.position = worldPos;
        instExplosion.Init(size, damage);
    }

    // Create Ink
    public void CreatePlayerInk(Vector3 worldPos, float size = 1f)
    {
        var instInk = GameObjectPool.Instantiate<PlayerInk>(mPlayerInkPrefab.gameObject);
        instInk.transform.position = worldPos;
        instInk.Init(Color.white, size);
    }

    // Create Egg
    public void CreateEgg(Vector3 worldPos, int count)
    {
        for (int cnt = 0; cnt < count; ++cnt)
        {
            var instEgg = GameObjectPool.Instantiate<Egg>(mEggPrefab.gameObject);
            instEgg.Init(worldPos, worldPos + new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f)));
        }
    }

    // Create Bullet
    public void CreateBullet(PlayerInfoData playerInfoData, Vector3 worldPos, Vector3 eulerAngle, float time)
    {
        var instBullet = GameObjectPool.Instantiate<Bullet>(mBulletPrefab.gameObject);
        instBullet.transform.position = worldPos;
        instBullet.transform.eulerAngles = eulerAngle;

        instBullet.Init(playerInfoData, time);
    }

    // Info Data
    public UpgradeInfo GetUpgradeInfoByType(EUpgreadeType type)
    {
        return mUpgradeInfo.UpgradeInfoList[(int)type];
    }

    // UI
    public void SetSkillUI(ref SubInfo info)
    {
        mPlayerUI.SetSkillUI(ref info);
    }
    public void SetSkillUI(ref SpecialInfo info)
    {
        mPlayerUI.SetSkillUI(ref info);
    }
    public void PlayUISoundSFX(ESFXClip clip)
    {
        AudioManager.Instance.PlayOneShotSFX(ESFXClip.KumaVoice, mPlayer.transform);
    }

    // Title
    public void MoveLobbyScene()
    {
        CTSManager.CancelAll();
        SceneLoader.Instance.LoadSceneByName("LobbyScene");
        //StartMoveLobby().Forget();
    }

    private async UniTask StartMoveLobby()
    {
        ObserverCenter.Instance.SendNotification(WAVE_END_KEY);
        await UniTask.WaitForSeconds(0.5f, true);
    }
}
