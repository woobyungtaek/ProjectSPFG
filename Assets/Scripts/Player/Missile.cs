using UnityEngine;

using Cysharp.Threading.Tasks;
using System.Threading;
using WBTWeen;

public class Missile : MonoBehaviour
{
    [SerializeField] private Transform mImageTrs;
    [SerializeField] private Transform mShadowTrs;

    private float mDamage;
    private float mSize;

    public void Init(float damage, float size)
    {
        mDamage = damage;
        mSize = size;
        mShadowTrs.transform.localScale = Vector3.zero;
        mImageTrs.transform.localPosition = Vector3.up * Random.Range(1f, 2f);

        mImageTrs.transform.MoveLocal(Vector3.zero, 0.5f).OnComplete(MoveEndCallback);
        mShadowTrs.transform.Scale(Vector3.one, 0.5f);
    }

    private void MoveEndCallback()
    {
        GameManager.Instance.CreateExplosion(transform.position, mSize, mDamage);
        GameObjectPool.ReturnObject(gameObject);
    }
}
