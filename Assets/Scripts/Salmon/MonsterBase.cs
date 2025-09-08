using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

public class MonsterBase : MonoBehaviour
{
    private static string ATTACK_KEY = "Attack";

    [SerializeField] private SpriteRenderer mMonsterSR;
    [SerializeField] private Animator mAnimator;
    [SerializeField] private Hitbox mHitBox;
    
    [SerializeField] private Transform mInkTRS;
    [SerializeField] private Transform mAttackBox;

    [SerializeField] private Rigidbody2D mRigidbody;
    [SerializeField] private CircleCollider2D mHitCollider;
    [SerializeField] private BoxCollider2D mAttackCollider;

    private SalmonInfo mCurrentInfo;

    private float mHP;

    private CancellationTokenSource mCTS;

    private Transform mTargetTrs;

    private void Start()
    {
        ObserverCenter.Instance.AddObserver(ReturnByNoti,GameManager.WAVE_END_KEY);
    }
    private void OnDestroy()
    {
        CTSManager.Cancel(mCTS);
    }

    private void ReturnByNoti(Notification noti)
    {
        CTSManager.Cancel(mCTS);
        GameObjectPool.ReturnObject(gameObject);
    }

    public void Init(Transform targetTRS, SalmonInfo info)
    {
        SalmonSpawner.CurrentCount += 1;

        mCurrentInfo = info;
        mTargetTrs = targetTRS;

        mHP = info.HP;
        mAnimator.runtimeAnimatorController = info.AniController;

        mAttackBox.gameObject.SetActive(false);
        mAttackCollider.offset = info.Att_Offset;
        mAttackCollider.size = info.Att_Size;
        mAttackCollider.transform.localScale = new Vector3(1f, 1f, info.Damage);

        mHitBox.HitFunc = OnHit;
        mHitCollider.radius = info.HitboxRadius;

        mInkTRS.localScale = Vector3.one * info.InkSize;

        mCTS = CTSManager.CancelAndReset(mCTS);
        MoveTask().Forget();
    }

    private void OnHit(Collider2D collision, float damage)
    {
        mHP -= damage;
        if (mHP > 0) { return; }

        AudioManager.Instance.PlayOneShotSFX(ESFXClip.SalmonHit, transform);

        var manager = GameManager.Instance;
        manager.CreateEgg(transform.position, mCurrentInfo.EggCount);
        manager.CreatePlayerInk(transform.position, mCurrentInfo.DieInkSize);
        PlayRecordManager.Instance.TotalScore += mCurrentInfo.Score;

        CTSManager.Cancel(mCTS);
        GameObjectPool.ReturnObject(gameObject);
        SalmonSpawner.CurrentCount -= 1;
    }

    private async UniTask MoveTask()
    {
        while (true)
        {
            var dir = (Vector2)(mTargetTrs.position - transform.position);
            var dist = dir.magnitude;
            if (dist <= mCurrentInfo.RecognitionRange)
            {
                mRigidbody.linearVelocity = Vector2.zero;
                Attack(dir.x);
                break;
            }

            await UniTask.WaitForFixedUpdate(cancellationToken: mCTS.Token);

            mRigidbody.linearVelocity = dir.normalized * mCurrentInfo.MoveSpeed * Time.fixedDeltaTime;
            mMonsterSR.flipX = dir.x > 0;
        }

        CTSManager.Cancel(mCTS);
    }
    private void Attack(float x)
    {
        if (x > 0)
        {
            mAttackBox.localEulerAngles = Vector3.up * 180f;
        }
        else
        {
            mAttackBox.localEulerAngles = Vector3.zero;
        }
        mMonsterSR.flipX = x > 0;
        mAnimator.SetTrigger(ATTACK_KEY);
    }
    public void OnAttackBox()
    {
        AudioManager.Instance.PlayOneShotSFX(ESFXClip.SalmonAttack, transform);
        mAttackBox.gameObject.SetActive(true);
    }
    public void EndAttack()
    {
        mAttackBox.gameObject.SetActive(false);
        mCTS = CTSManager.CancelAndReset(mCTS);
        MoveTask().Forget();
    }

}
