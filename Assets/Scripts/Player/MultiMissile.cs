using UnityEngine;

using Cysharp.Threading.Tasks;
using System.Threading;


public class MultiMissile : MonoBehaviour
{
    public static Missile MissilePrefab;
    private CancellationTokenSource mCTS;

    // 범위내에 미사일을 생성한다.
    private float mRadius;
    private int mCount;
    private float mDamage;
    private float mExplosionSize;

    public void Init(float radius, int count, float damage, float explosionSize)
    {
        //
        mRadius = radius;
        mCount = count;
        mDamage = damage;
        mExplosionSize = explosionSize;

        mCTS = CTSManager.CancelAndReset(mCTS);
        CreateMissile().Forget();
    }

    private async UniTask CreateMissile()
    {
        AudioManager.Instance.PlayOneShotSFX(ESFXClip.MultiMissileFire, transform);
        for (int cnt = 0; cnt < mCount; ++cnt)
        {
            await UniTask.WaitForSeconds(0.1f, cancellationToken: mCTS.Token);
            float rndX = Random.Range(-mRadius, mRadius);
            float rndY = Random.Range(-mRadius, mRadius);

            Vector3 pos = transform.position + new Vector3(rndX, rndY, 0);
            var instMissile = GameObjectPool.Instantiate<Missile>(MissilePrefab.gameObject);
            instMissile.transform.position = pos;
            instMissile.Init(mDamage, mExplosionSize);
        }

        GameObjectPool.ReturnObject(gameObject);
    }
}