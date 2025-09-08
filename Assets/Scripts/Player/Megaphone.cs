using UnityEngine;

using Cysharp.Threading.Tasks;
using System.Threading;
using WBTWeen;

public class Megaphone : MonoBehaviour
{
    [SerializeField] private Transform mLaserTRS;
    [SerializeField] private Transform mHitboxTRS;
    private float mDamage;
    public void Init(bool bClockwise, float damage, float angle)
    {

        AudioManager.Instance.PlayOneShotSFX(ESFXClip.MegaphoneFire, transform);

        float dir = -1;
        if (bClockwise) { dir = 1; }
        mDamage = damage;
        mLaserTRS.transform.localScale = new Vector3(0, 0, 1);
        mHitboxTRS.transform.localScale = new Vector3(1, 1, damage);

        var currentAngle = transform.eulerAngles;
        var targetAngle = currentAngle + new Vector3(0, 0, angle * dir);


        transform.EulerAngles(currentAngle, targetAngle, 1f).SetDelay(1f).OnComplete(MegaphoneEnd);

        mLaserTRS.Scale(new Vector3(0.2f, 0f, 1), new Vector3(25f, 0.5f, 1), 1f).OnComplete(OffLaser);
    }

    private void OffLaser()
    {
        mLaserTRS.Scale(new Vector3(25f, 0.5f, mDamage), new Vector3(25f, 0f, mDamage), 1f);
    }
    private void MegaphoneEnd()
    {
        mLaserTRS.transform.localScale = new Vector3(0,0,1);
        GameObjectPool.ReturnObject(gameObject);
    }
}
