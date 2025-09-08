using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

public class Bullet : MonoBehaviour
{
    [SerializeField] private SpriteRenderer mBulletSR;

    private CancellationTokenSource mMoveCTS;
    private float mMoveTime;
    private float mSpeed;

    private int mDropCount;
    private float mDropTime;

    private Color32 mBulletColor;

    private Vector3 mDamageVec = Vector3.one;

    private float mInkSize;

    public void Init(PlayerInfoData data, float moveTime)
    {
        // 초기화
        mDamageVec.z = data.BulletDmg;
        transform.localScale = mDamageVec;
        mBulletColor = data.InkColor;
        mBulletSR.color = mBulletColor;
        mMoveTime = moveTime;
        mSpeed = data.BulletSpd;
        mInkSize = data.BulletInkSize;

        mDropCount = Random.Range(1, 3);
        mDropTime = Random.Range(0f, mMoveTime * 0.9f);

        // 코루틴 시작
        mMoveCTS = CTSManager.CancelAndReset(mMoveCTS);
        MoveTask().Forget();
    }


    private async UniTask MoveTask()
    {
        while (true)
        {
            mMoveTime -= Time.fixedDeltaTime;
            mDropTime -= Time.fixedDeltaTime;

            transform.position += -transform.right * mSpeed * Time.fixedDeltaTime;
            await UniTask.WaitForFixedUpdate(cancellationToken: mMoveCTS.Token);
            float inkSize = mInkSize * 0.85f;
            if (mDropCount > 0 && mDropTime < 0) 
            {
                mDropCount -= 1;
                mDropTime = Random.Range(mMoveTime * 0.1f, mMoveTime * 0.9f);
                GameManager.Instance.CreatePlayerInk(transform.position , inkSize);
            }
            if (mMoveTime <= 0) { break; }
        }

        // 잉크 생성
        GameManager.Instance.CreatePlayerInk(transform.position, mInkSize);

        // 오브젝트 풀 반환
        GameObjectPool.ReturnObject(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CTSManager.Cancel(mMoveCTS);
        GameObjectPool.ReturnObject(gameObject);
    }
}