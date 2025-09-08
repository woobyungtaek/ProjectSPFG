using UnityEngine;

using Cysharp.Threading.Tasks;
using System.Threading;
using WBTWeen;
using System.Collections.Generic;

public class Explosion : MonoBehaviour
{
    private CancellationTokenSource mCTS;
    private Vector3 mDamageVec = Vector3.one;

    [SerializeField] private CircleCollider2D mCollider;

    public void Init(float size, float damage)
    {
        mDamageVec.z = damage;
        transform.localScale = mDamageVec;
        mCollider.radius = 0.1f * size;

        mCTS = CTSManager.CancelAndReset(mCTS);
        ExplosionTask(size).Forget();
    }

    private async UniTask ExplosionTask(float size)
    {
        await UniTask.WaitForFixedUpdate(cancellationToken : mCTS.Token);
        AudioManager.Instance.PlayOneShotSFX(ESFXClip.Explosion, transform);
        GameManager.Instance.CreatePlayerInk(transform.position, size);
        GameObjectPool.ReturnObject(gameObject);
    }
}
