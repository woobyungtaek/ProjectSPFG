using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

public class TriangleBomb : MonoBehaviour
{
    [SerializeField] private Rigidbody2D mRigidBody;

    private CancellationTokenSource mCTS;

    public void Init(Vector3 eulerAngles, float time, float explosionSize, float damage)
    {

        transform.eulerAngles = eulerAngles;
        mRigidBody.linearVelocity = transform.right * -1.5f;
        mCTS = CTSManager.CancelAndReset(mCTS);
        FireTask(time, explosionSize, damage).Forget();
    }

    private async UniTask FireTask(float time, float size, float damage)
    {
        AudioManager.Instance.PlayOneShotSFX(ESFXClip.TriangleBombFire, transform);
        await UniTask.WaitForSeconds(time, cancellationToken: mCTS.Token);

        GameManager.Instance.CreateExplosion(transform.position, size, damage);

        GameObjectPool.ReturnObject(gameObject);
    }
}
