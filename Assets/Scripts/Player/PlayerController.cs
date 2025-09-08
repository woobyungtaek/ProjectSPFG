using UnityEngine;

using Cysharp.Threading.Tasks;
using System.Threading;
using WBTWeen;

/*
 체크 컬러 : 흰색, 검은색
 색칠 컬러 : 설정한 색으로
 */

public enum EOnColorState
{
    NoInk,
    OrtherInk,
    PlayerInk
}
public enum EDiveState
{
    None,
    Inkling,
    Dive
}

public class PlayerController : MonoBehaviour
{
    // Animator Key
    private static readonly string PLAYER_ANI_KEY = "PlayerAniKey";
    private static readonly string PLAYER_ANI_ISMOVING = "IsMoving";

    // Player UI Key
    public static readonly string PLAYER_HP_KEY = "PLAYER_HP_KEY";
    public static readonly string PLAYER_MAX_HP_KEY = "PLAYER_MAX_HP_KEY";
    public static readonly string PLAYER_INK_KEY = "PLAYER_INK_KEY";
    public static readonly string PLAYER_MAX_INK_KEY = "PLAYER_MAX_INK_KEY";

    // Shop & Upgrade Key
    public static readonly string HP_RECOVER_KEY = "HP_RECOVER_KEY";
    public static readonly string STAT_UPGRADE_KEY = "STAT_UPGRADE_KEY";
    public static readonly string SUB_SELECT_KEY = "SUB_SELECT_KEY";
    public static readonly string SPECIAL_SELECT_KEY = "SPECIAL_SELECT_KEY";
    public static readonly string SKILL_UPGRADE_KEY = "SKILL_UPGRADE_KEY";

    private enum EPlayerAni
    {
        Normal = 0,
        Inkling = 1
    }

    private CancellationTokenSource mFireCTS;
    private CancellationTokenSource mHitCTS;

    [SerializeField] private Camera mPlayerCamera;
    [SerializeField] private ColorChecker mColorChecker;

    [SerializeField] private PlayerInfoData mPlayerData;
    private float mGapDist = 0f;
    public Color GetPlayerColor
    {
        get => mPlayerData.InkColor;
    }

    private float mMoveSpeed;
    private MVC_Data<float> mHP = new MVC_Data<float>(PLAYER_HP_KEY);
    private MVC_Data<float> mMaxHP = new MVC_Data<float>(PLAYER_MAX_HP_KEY);
    private MVC_Data<float> mInk = new MVC_Data<float>(PLAYER_INK_KEY);
    private MVC_Data<float> mMaxInk = new MVC_Data<float>(PLAYER_MAX_INK_KEY);

    private Vector2 mMoveDir = Vector2.zero;

    private EDiveState mDiveState;
    private EDiveState mLastDiveState;

    //RidgidBody
    [SerializeField] private Hitbox mHitbox;
    [SerializeField] private Rigidbody2D mRigidbody;
    [SerializeField] private CircleCollider2D mEggGetCollider;

    // Animator
    [SerializeField] private Animator mPlayerAnimtor;
    private bool mbLastMoveFlag = false;

    // Weapon
    [SerializeField] private AnimationCurve mWeaponAniCurve;
    [SerializeField] private Transform mWeaponTrs;
    [SerializeField] private Transform mWeaponAniTrs;
    [SerializeField] private Transform mBulletStartTrs;
    [SerializeField] private Transform mCrosshairTrs;
    [SerializeField] private Transform[] mSpreadRangeTrsArr = new Transform[2];
    [SerializeField] private Transform[] mMegaphoneTrsArr = new Transform[6];

    // Sprite Renderer
    [SerializeField] private SpriteRenderer mWeaponSR;
    [SerializeField] private SpriteRenderer mPlayerSR;
    [SerializeField] private SpriteRenderer mPlayerInklingSR;
    [SerializeField] private SpriteRenderer mCrosshairSR;

    // sub
    [SerializeField] private TriangleBomb mTriangleBombPrefab;
    [SerializeField] private Sprinkler mSprinklerPrefab;
    [SerializeField] private Trap mTrapPrefab;

    // special
    [SerializeField] private Shark mSharkPrefab;
    [SerializeField] private MultiMissile mMultiMissilePrefab;
    [SerializeField] private Missile mMissilePrefab;
    [SerializeField] private Megaphone mMegaphonePrefab;

    // if choose skill then set infodata & need call gamemanager.SetEachUI
    private SubInfo mCurrentSub;
    private SpecialInfo mCurrentSpecial;
    private SkillUseData mSubUseData = new SkillUseData(SubInfo.COOLTIME_KEY, SubInfo.COUNT_KEY);
    private SkillUseData mSpecialUseData = new SkillUseData(SpecialInfo.COOLTIME_KEY, SpecialInfo.COUNT_KEY);
    public SubInfo GetSubInfo=> mCurrentSub;
    public SpecialInfo GetSpecialInfo=> mCurrentSpecial;


    public bool IsCanUpdate
    {
        set
        {
            mbUpdate = value;
        }
    }
    private bool mbUpdate = true;
    private bool mbCanFire = true;
    private bool mbHitFlag = false;
    private float mCurrentAngle;
    private float mCurrentDist;

    // Info View
    [SerializeField] private GameObject mDiveInfo;

    // Audio
    [SerializeField] private AudioSource mPlayerAudioSource;
    [SerializeField] private AudioSource mMoveAudioSource;

    private AudioClip mWalkClip;
    private AudioClip mInklingClip;
    private AudioClip mHitClip;
    private AudioClip mDiveClip;

    private void Start()
    {
        ObserverCenter.Instance.AddObserver(ExcuteHPRecover, HP_RECOVER_KEY);
        ObserverCenter.Instance.AddObserver(ExcuteStatUpgrade, STAT_UPGRADE_KEY);
        ObserverCenter.Instance.AddObserver(ExcuteSelectSub, SUB_SELECT_KEY);
        ObserverCenter.Instance.AddObserver(ExcuteSelectSpecial, SPECIAL_SELECT_KEY);
        ObserverCenter.Instance.AddObserver(ExcuteSkillUpgrade, SKILL_UPGRADE_KEY);

        mWalkClip = AudioManager.Instance.GetSFX(ESFXClip.PlayerMoveWalk);
        mHitClip = AudioManager.Instance.GetSFX(ESFXClip.PlayerHit);
        mDiveClip = AudioManager.Instance.GetSFX(ESFXClip.PlayerDive);
        mInklingClip = AudioManager.Instance.GetSFX(ESFXClip.PlayerMoveInkling);
    }

    public void Clear(PlayerInfo info)
    {
        mPlayerData = info.PlayerData;

        // Init
        mHitbox.HitFunc = OnHit;

        SetMoveSpeed(mPlayerData.MoveSpd_Walk);

        mGapDist = (mWeaponTrs.position - mBulletStartTrs.position).magnitude;

        mPlayerInklingSR.color = GetPlayerColor;

        mMaxHP.Value = mPlayerData.MaxHP;
        mHP.Value = mMaxHP.Value;
        mMaxInk.Value = mPlayerData.MaxInk;
        mInk.Value = mMaxInk.Value;

        mEggGetCollider.radius = mPlayerData.EggGetRange;

        mSubUseData.Clear();
        mSpecialUseData.Clear();

        // flag reset
        mbUpdate = true;
        mbCanFire = true;
        mbHitFlag = false;
        mDiveState = EDiveState.None;
        mLastDiveState = EDiveState.None;

        mPlayerAnimtor.SetInteger(PLAYER_ANI_KEY, (int)EPlayerAni.Normal);
        mPlayerAnimtor.SetBool(PLAYER_ANI_ISMOVING, false);

        mDiveInfo.gameObject.SetActive(false);
        mPlayerInklingSR.gameObject.SetActive(false);
        mWeaponTrs.gameObject.SetActive(true);
        mPlayerSR.gameObject.SetActive(true);

        // Token Reset
        CancelCTS();
    }

    public void CancelCTS()
    {
        mFireCTS = CTSManager.CancelAndReset(mFireCTS);
        mHitCTS = CTSManager.CancelAndReset(mHitCTS);
    }

    public void WaveEnd()
    {
        IsCanUpdate = false;
        mDiveState = EDiveState.None;
        RefreshDiveState();

        mPlayerAnimtor.SetInteger(PLAYER_ANI_KEY, (int)EPlayerAni.Normal);
        mPlayerAnimtor.SetBool(PLAYER_ANI_ISMOVING, false);
    }

    private void FixedUpdate()
    {
        if (!mbUpdate) { return; }

        // Ink Charge
        RechargeInk();

        // Move
        Move();
    }
    private void Update()
    {
        if (!mbUpdate) { return; }

        //// Ink Charge
        //RechargeInk();

        //// Move
        //Move();

        // Color State
        var colorState = GetColorState();
        SetSpeedByColor(colorState);

        // Dive Check
        mDiveState = EDiveState.None;
        if (Input.GetKey(KeyCode.Space))
        {
            switch (colorState)
            {
                case EOnColorState.OrtherInk:
                    break;
                case EOnColorState.PlayerInk:
                    mDiveState = EDiveState.Dive;
                    SetMoveSpeed(mPlayerData.MoveSpd_InklingDive);
                    break;
                default:
                    mDiveState = EDiveState.Inkling;
                    break;
            }
        }

        // WeaponState
        SetWeaponState();

        // Attack Input
        if (Input.GetMouseButton(0))
        {
            mDiveState = EDiveState.None;
            if (mMoveSpeed > mPlayerData.MoveSpd_Fire)
            {
                SetMoveSpeed(mPlayerData.MoveSpd_Fire);
            }
            Fire();
        }

        if (Input.GetKeyDown(KeyCode.E) && mSubUseData.IsActive)
        {
            mSubUseData?.SkillFunc();
        }

        if (Input.GetKeyDown(KeyCode.Q) && mSpecialUseData.IsActive)
        {
            mSpecialUseData?.SkillFunc();
        }

        RefreshDiveState();
    }

    // Common
    private EOnColorState GetColorState()
    {
        var color = mColorChecker.GetColorByCoordi(mRigidbody.transform.position);
        if (color.a == 0) { return EOnColorState.NoInk; }
        else if (color.r == 0) { return EOnColorState.OrtherInk; }
        return EOnColorState.PlayerInk;
    }

    // Move
    private void Move()
    {
        bool bMoveFlag = false;

        mMoveDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));//플레이어 입력
        if (mMoveDir != Vector2.zero)
        {
            bMoveFlag = true;
        }

        if (mbHitFlag)
        {
            mRigidbody.linearVelocity += mMoveDir.normalized * (mMoveSpeed / 100f) * Time.fixedDeltaTime;
        }
        else
        {
            mRigidbody.linearVelocity = mMoveDir.normalized * mMoveSpeed * Time.fixedDeltaTime;
        }

        if (mbLastMoveFlag != bMoveFlag)
        {
            mbLastMoveFlag = bMoveFlag;
            mPlayerAnimtor.SetBool(PLAYER_ANI_ISMOVING, bMoveFlag);
        }
    }
    private void SetSpeedByColor(EOnColorState colorState)
    {
        switch (colorState)
        {
            case EOnColorState.OrtherInk:
                SetMoveSpeed(mPlayerData.MoveSpd_Slow);
                break;
            default:
                SetMoveSpeed(mPlayerData.MoveSpd_Walk);
                break;
        }
    }
    private void SetMoveSpeed(float spd)
    {
        mMoveSpeed = spd;
    }

    // Hit
    private void OnHit(Collider2D collision, float damage)
    {
        if (mbHitFlag) { return; }
        mPlayerAudioSource.PlayOneShot(mHitClip);
        mHP.Value -= damage;
        if (mHP.Value <= 0)
        {
            GameManager.Instance.SetGameState(EGameState.GameOver);
            return;
        }

        mbHitFlag = true;
        mHitCTS = CTSManager.CancelAndReset(mHitCTS);
        HitFlagTimeTask().Forget();

        var dir = transform.position - collision.transform.position;
        mRigidbody.linearVelocity = dir.normalized * 100f * Time.fixedDeltaTime;
    }
    private async UniTask HitFlagTimeTask()
    {
        await UniTask.WaitForSeconds(mPlayerData.HitFlagTime, cancellationToken: mHitCTS.Token);
        mbHitFlag = false;
    }

    // Attack
    private void SetWeaponState()
    {
        AngleAndDistance(mWeaponTrs.position, out mCurrentAngle, out mCurrentDist);

        mCurrentDist = Mathf.Clamp(mCurrentDist, mPlayerData.WeaponRange_Min, mPlayerData.WeaponRange_Max);
        mCrosshairTrs.transform.localPosition = Vector3.left * mCurrentDist;
        mCrosshairSR.transform.eulerAngles = Vector3.zero;

        mCurrentDist -= mGapDist;

        var spreadVec = Vector3.up * (mCurrentDist * Mathf.Tan(mPlayerData.SpreadAngle * Mathf.Deg2Rad));
        mSpreadRangeTrsArr[0].localPosition = spreadVec;
        mSpreadRangeTrsArr[1].localPosition = -spreadVec;

        var angleVec = new Vector3(0, 0, mCurrentAngle);
        mWeaponTrs.localEulerAngles = angleVec;
        mPlayerInklingSR.transform.localEulerAngles = angleVec;
        bool bRight = mCurrentAngle >= 90 && mCurrentAngle < 270;

        mPlayerSR.flipX = bRight;
        mWeaponSR.flipY = bRight;
    }
    public void AngleAndDistance(Vector3 startPos, out float angle, out float distance)
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = -mPlayerCamera.transform.position.z;
        Vector3 mouseWorldPos = mPlayerCamera.ScreenToWorldPoint(mouseScreenPos);

        Vector3 direction = mouseWorldPos - startPos;
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        distance = direction.magnitude;
        angle += 180f;
    }
    private async UniTask FireCooltimeTask()
    {
        await UniTask.WaitForSeconds(mPlayerData.FireCooltime, cancellationToken: mFireCTS.Token);
        mbCanFire = true;
    }
    private void Fire()
    {
        if (!mbCanFire) { return; }
        if (mInk.Value < mPlayerData.InkUsage_Main) { return; }

        AudioManager.Instance.PlayOneShotSFX(ESFXClip.PlayerFire, transform);

        mWeaponAniTrs.localEulerAngles = Vector3.zero;

        mInk.Value -= mPlayerData.InkUsage_Main;
        mbCanFire = false;

        var spreadAngle = Random.Range(-mPlayerData.SpreadAngle, mPlayerData.SpreadAngle);

        // 거리, 속력으로 시간 계산
        var time = mCurrentDist / mPlayerData.BulletSpd;

        // 총알 생성
        GameManager.Instance.CreateBullet(
            mPlayerData,
            mBulletStartTrs.transform.position,
            mBulletStartTrs.transform.eulerAngles + new Vector3(0, 0, spreadAngle),
            time
        );

        // 바닥에 잉크 생성
        GameManager.Instance.CreatePlayerInk(transform.position, 1.3f);

        mFireCTS = CTSManager.CancelAndReset(mFireCTS);
        FireCooltimeTask().Forget();

        mWeaponAniTrs.transform.LocalEulerAngles(Vector3.zero, Vector3.forward * 15f, 0.1f).SetEase(mWeaponAniCurve);
    }

    // Sub
    private void SetSubSkill()
    {
        switch (mCurrentSub.SubType)
        {
            case ESubType.TriangleBomb:
                mSubUseData.SkillFunc = FireTriangleBomb;
                break;
            case ESubType.Sprinkler:
                mSubUseData.SkillFunc = SetSprinkler;
                break;
            case ESubType.Trap:
                mSubUseData.SkillFunc = SetTrap;
                Trap.CreateTrap(mCurrentSub.Count, mTrapPrefab);
                break;
        }
        mSubUseData.SetEndFunc(mCurrentSub.SubType);

        GameManager.Instance.SetSkillUI(ref mCurrentSub);
        mSubUseData.IsActive = true;
        mSubUseData.MaxCooltime = mCurrentSub.Cooltime;
        mSubUseData.MaxCount = mCurrentSub.Count;
        mSubUseData.Cooltime.Value = 0f;
        mSubUseData.Count.Value = 0;
    }
    private void FireTriangleBomb()
    {
        // Cooldown check
        if (!mSubUseData.IsAvailable_Cooltime) { return; }
        var instBomb = GameObjectPool.Instantiate<TriangleBomb>(mTriangleBombPrefab.gameObject);
        instBomb.transform.position = transform.position;
        instBomb.Init(mBulletStartTrs.transform.eulerAngles, mCurrentSub.Delay, mCurrentSub.Size, mCurrentSub.Damage);

        // Cooldown Start
        mSubUseData.StartCooldown(mCurrentSub.Cooltime);
    }
    private void SetSprinkler()
    {
        // Count Check
        if (!mSubUseData.IsAvailable_Count) { return; }
        var instSprinkler = GameObjectPool.Instantiate<Sprinkler>(mSprinklerPrefab.gameObject);
        instSprinkler.transform.position = transform.position;
        instSprinkler.Init(mCurrentSub.Size, mCurrentSub.Damage, mCurrentSub.Delay);

        // Count Refresh
        mSubUseData.Count.Value += 1;
    }
    private void SetTrap()
    {
        // Count Check
        if (!mSubUseData.IsAvailable_Count) { return; }
        var instTrap = Trap.GetTrap();// GameObjectPool.Instantiate<Trap>(mTrapPrefab.gameObject);
        instTrap.transform.position = transform.position;
        instTrap.Init(mCurrentSub.Delay, mCurrentSub.Size, mCurrentSub.Damage, mCurrentSub.SenseSize);

        // Count
        mSubUseData.Count.Value += 1;

        // CoolDown Start
        mSubUseData.StartCooldown(mCurrentSub.Cooltime);
    }

    //Special
    private void SetSpecialSkill()
    {
        switch (mCurrentSpecial.SpecialType)
        {
            case ESpecialType.MultiMissile:
                mSpecialUseData.SkillFunc = CreateMultiMissile;
                break;
            case ESpecialType.Shark:
                mSpecialUseData.SkillFunc = CreateShark;
                break;
            case ESpecialType.Megaphone:
                mSpecialUseData.SkillFunc = CreateMegaphone;
                break;
        }
        GameManager.Instance.SetSkillUI(ref mCurrentSpecial);
        mSpecialUseData.IsActive = true;
        mSpecialUseData.MaxCooltime = mCurrentSpecial.Cooltime;
        mSpecialUseData.Cooltime.Value = 0f;
    }
    private void CreateShark()
    {
        if (!mSpecialUseData.IsAvailable_Cooltime) { return; }

        var instShark = GameObjectPool.Instantiate<Shark>(mSharkPrefab.gameObject);
        instShark.Init(transform.position, mCurrentAngle, mPlayerSR.flipX, mCurrentSpecial.Damage, mCurrentSpecial.Damage, mCurrentSpecial.Radius, mCurrentSpecial.Size);
        // CoolDown Start
        mSpecialUseData.StartCooldown(mCurrentSpecial.Cooltime);
    }
    private void CreateMultiMissile()
    {
        if (!mSpecialUseData.IsAvailable_Cooltime) { return; }
        MultiMissile.MissilePrefab = mMissilePrefab;
        var instMultiMissile = GameObjectPool.Instantiate<MultiMissile>(mMultiMissilePrefab.gameObject);
        instMultiMissile.transform.position = mCrosshairTrs.position;
        instMultiMissile.Init(mCurrentSpecial.Radius, mCurrentSpecial.Count, mCurrentSpecial.Damage, mCurrentSpecial.Size);
        // CoolDown Start
        mSpecialUseData.StartCooldown(mCurrentSpecial.Cooltime);
    }

    private void CreateMegaphone()
    {
        if (!mSpecialUseData.IsAvailable_Cooltime) { return; }
        mSpecialUseData.mUseCTS = CTSManager.CancelAndReset(mSpecialUseData.mUseCTS);
        MegaphoneCreateTask(mCurrentSpecial.Radius, mCurrentSpecial.Count).Forget();
        // CoolDown Start
        mSpecialUseData.StartCooldown(mCurrentSpecial.Cooltime);
    }
    private async UniTask MegaphoneCreateTask(float moveAngle, int lineIndex = 0)
    {
        for (int index = 0; index <= lineIndex; ++index)
        {
            CreateMegaphoneObject(index * 2, moveAngle);
            CreateMegaphoneObject(index * 2 + 1, moveAngle);

            await UniTask.WaitForSeconds(0.5f, cancellationToken: mSpecialUseData.mUseCTS.Token);
        }
    }
    private void CreateMegaphoneObject(int index, float moveAngle)
    {
        var pos = mMegaphoneTrsArr[index].position;
        AngleAndDistance(pos, out float angle, out float distance);

        var instMegaphone = GameObjectPool.Instantiate<Megaphone>(mMegaphonePrefab.gameObject);
        instMegaphone.transform.position = pos;
        instMegaphone.transform.eulerAngles = new Vector3(0, 0, angle);

        instMegaphone.Init((index % 2) != 0, 3f, moveAngle);
    }

    // Skill Clear (Wave Start / Skill init)
    public void SkillInitAtBreakTime()
    {
        if (mSubUseData.IsActive) { SetSubSkill(); }
        if (mSpecialUseData.IsActive) { SetSpecialSkill(); }
    }

    // Ink
    private void RechargeInk()
    {
        if (mInk.Value >= mMaxInk.Value) { return; }

        float chargeSpd = 1;
        switch (mDiveState)
        {
            case EDiveState.Dive:
                chargeSpd = mPlayerData.InkRecharge_Dive;
                break;
            default:
                chargeSpd = mPlayerData.InkRecharge_Normal;
                break;
        }
        mInk.Value += Time.fixedDeltaTime * chargeSpd;
        if (mInk.Value > mMaxInk.Value) { mInk.Value = mMaxInk.Value; }
    }
    public void FullChargeInk()
    {
        mInk.Value = mMaxInk.Value;
    }

    // Dive
    private void RefreshDiveState()
    {
        if (mDiveState == mLastDiveState) { return; }
        mLastDiveState = mDiveState;

        switch (mDiveState)
        {
            case EDiveState.None:
                mPlayerAnimtor.SetInteger(PLAYER_ANI_KEY, (int)EPlayerAni.Normal);
                mDiveInfo.gameObject.SetActive(false);
                mPlayerInklingSR.gameObject.SetActive(false);
                mWeaponTrs.gameObject.SetActive(true);
                mPlayerSR.gameObject.SetActive(true);
                break;
            case EDiveState.Inkling:
                mPlayerAnimtor.SetInteger(PLAYER_ANI_KEY, (int)EPlayerAni.Inkling);
                mDiveInfo.gameObject.SetActive(false);
                mPlayerInklingSR.gameObject.SetActive(true);
                mWeaponTrs.gameObject.SetActive(false);
                mPlayerSR.gameObject.SetActive(false);
                break;
            case EDiveState.Dive:
                mPlayerAnimtor.SetInteger(PLAYER_ANI_KEY, (int)EPlayerAni.Inkling);
                mPlayerAudioSource.PlayOneShot(mDiveClip);
                GameManager.Instance.CreatePlayerInk(transform.position);
                mDiveInfo.gameObject.SetActive(true);
                mPlayerInklingSR.gameObject.SetActive(false);
                mWeaponTrs.gameObject.SetActive(false);
                mPlayerSR.gameObject.SetActive(false);
                break;
        }
    }

    //Animation Callback
    public void PlayWalkSFX()
    {
        mMoveAudioSource.PlayOneShot(mWalkClip);
    }
    public void PlayInklingSFX()
    {
        mMoveAudioSource.PlayOneShot(mInklingClip);
    }


    // Notification
    private void ExcuteHPRecover(Notification noti)
    {
        var args = noti.Data as PlayerNotiArgs;
        if (args == null) { return; }

        HPRecover(args.HPRecoverValue);
    }
    private void HPRecover(float value)
    {
        var hp = mHP.Value;
        hp += value;
        if (hp > mMaxHP.Value)
        {
            hp = mMaxHP.Value;
        }

        mHP.Value = hp;
    }

    private void ExcuteStatUpgrade(Notification noti)
    {
        var args = noti.Data as PlayerNotiArgs;
        if (args == null) { return; }

        switch (args.UpgradeInfo.UpgradeType)
        {
            case EUpgreadeType.SpeedWalk:
                mPlayerData.MoveSpd_Walk += args.UpgradeInfo.IncreaseValue;
                break;
            case EUpgreadeType.SpeedInkling:
                mPlayerData.MoveSpd_Inkling += args.UpgradeInfo.IncreaseValue;
                mPlayerData.MoveSpd_InklingDive += args.UpgradeInfo.IncreaseValue;
                break;
            case EUpgreadeType.InkRegist:
                mPlayerData.MoveSpd_Slow += args.UpgradeInfo.IncreaseValue;
                break;
            case EUpgreadeType.BulletSpread:
                mPlayerData.SpreadAngle += args.UpgradeInfo.IncreaseValue;
                if (mPlayerData.SpreadAngle < args.UpgradeInfo.MinValue) { mPlayerData.SpreadAngle = args.UpgradeInfo.MinValue; }
                break;
            case EUpgreadeType.InkChargeSpeed:
                mPlayerData.InkRecharge_Dive += args.UpgradeInfo.IncreaseValue;
                break;
            case EUpgreadeType.InkConsumeValue:
                mPlayerData.InkUsage_Main += args.UpgradeInfo.IncreaseValue;
                break;
            case EUpgreadeType.BulletDamage:
                mPlayerData.BulletDmg += args.UpgradeInfo.IncreaseValue;
                break;
            case EUpgreadeType.BulletInkSize:
                mPlayerData.BulletInkSize += args.UpgradeInfo.IncreaseValue;
                break;
            case EUpgreadeType.MaxHP:
                mPlayerData.MaxHP += args.UpgradeInfo.IncreaseValue;
                mMaxHP.Value = mPlayerData.MaxHP;
                HPRecover(args.UpgradeInfo.IncreaseValue);
                break;
            case EUpgreadeType.RapidSpeed:
                mPlayerData.FireCooltime += args.UpgradeInfo.IncreaseValue;
                if (mPlayerData.FireCooltime < args.UpgradeInfo.MinValue) { mPlayerData.FireCooltime = args.UpgradeInfo.MinValue; }
                break;
            case EUpgreadeType.EggGetRange:
                mPlayerData.EggGetRange += args.UpgradeInfo.IncreaseValue;
                mEggGetCollider.radius = mPlayerData.EggGetRange;
                break;
        }
    }

    private void ExcuteSelectSub(Notification noti)
    {
        var args = noti.Data as PlayerNotiArgs;
        if (args == null) { return; }

        mCurrentSub = args.SubInfo;
        SetSubSkill();
    }
    private void ExcuteSelectSpecial(Notification noti)
    {
        var args = noti.Data as PlayerNotiArgs;
        if (args == null) { return; }

        mCurrentSpecial = args.SpecialInfo;
        SetSpecialSkill();
    }

    private void ExcuteSkillUpgrade(Notification noti)
    {
        var args = noti.Data as PlayerNotiArgs;
        if (args == null) { return; }

        var upgradeInfo= args.SkillUpgradeInfo;

        switch (upgradeInfo.SkillType)
        {
            case ESkillType.Sub: mCurrentSub.Upgrade(upgradeInfo.UpgradeIndex); break;
            case ESkillType.Special: mCurrentSpecial.Upgrade(upgradeInfo.UpgradeIndex); break;
        }
    }
}

public class PlayerNotiArgs : NotificationArgs
{
    public float HPRecoverValue;

    public UpgradeInfo UpgradeInfo;
    public SubInfo SubInfo;
    public SpecialInfo SpecialInfo;
    public SkillUpgradeInfo SkillUpgradeInfo;

    public PlayerNotiArgs(float hp)
    {
        HPRecoverValue = hp;
    }

    public PlayerNotiArgs(UpgradeInfo info)
    {
        UpgradeInfo = info;
    }
    public PlayerNotiArgs(SubInfo info)
    {
        SubInfo = info;
    }
    public PlayerNotiArgs(SpecialInfo info)
    {
        SpecialInfo = info;
    }
    public PlayerNotiArgs(ESkillType type, int index)
    {
        SkillUpgradeInfo = new SkillUpgradeInfo(type, index);
    }
}

public class SkillUseData
{
    public CancellationTokenSource mUseCTS;
    public CancellationTokenSource mCooldownCTS;

    public float MaxCooltime;
    public int MaxCount;

    public MVC_Data<float> Cooltime;
    public MVC_Data<int> Count;

    public bool IsActive;
    public bool IsAvailable_Cooltime { get => Cooltime.Value <= 0; }
    public bool IsAvailable_Count { get => Count.Value < MaxCount; }

    public System.Action SkillFunc;
    public System.Action CooldownEndFunc;

    private float mSaveCooltime;

    public SkillUseData(string cooltimeKey, string countKey)
    {
        Cooltime = new MVC_Data<float>(cooltimeKey);
        Count = new MVC_Data<int>(countKey);
    }

    public void WaveEnd()
    {

    }

    public void Clear()
    {
        IsActive = false;
        CTSManager.Cancel(mCooldownCTS);
        CTSManager.Cancel(mUseCTS);

        SkillFunc = null;
        CooldownEndFunc = null;
    }

    public void StartCooldown(float maxCooltime)
    {
        mSaveCooltime = maxCooltime;
        if (Cooltime.Value > 0) { return; }
        Cooltime.Value = maxCooltime;
        mCooldownCTS = CTSManager.CancelAndReset(mCooldownCTS);
        CooldownTask(this).Forget();
    }
    private async UniTask CooldownTask(SkillUseData useData)
    {
        while (Cooltime.Value > 0)
        {
            Cooltime.Value -= Time.fixedDeltaTime;
            await UniTask.WaitForFixedUpdate(cancellationToken: mCooldownCTS.Token);
        }
        Cooltime.Value = 0;
        CooldownEndFunc?.Invoke();
    }

    public void SetEndFunc(ESubType subType)
    {
        switch (subType)
        {
            case ESubType.Trap:
                CooldownEndFunc = RechargeCount;
                break;
            default:
                CooldownEndFunc = null;
                break;
        }
    }
    private void RechargeCount()
    {
        int count = Count.Value;
        count -= 1;

        bool bFullCharge = count <= 0;
        if (bFullCharge)
        {
            count = 0;
        }
        Count.Value = count;

        //카운트가 남아 있으면 다시 쿨타임 돌려야함
        if (!bFullCharge)
        {
            StartCooldown(mSaveCooltime);
        }
    }
}

public struct SkillUpgradeInfo
{
    public SkillUpgradeInfo(ESkillType type, int index)
    {
        SkillType = type;
        UpgradeIndex = index;
    }

    public ESkillType SkillType;
    public int UpgradeIndex;
}