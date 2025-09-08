using UnityEngine;

using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;

public class Sprinkler : MonoBehaviour
{
    public static PlayerInfoData InfoData;
    [SerializeField] private Transform mFireTrs;
    
    private CancellationTokenSource mCTS;
    private float mCurrentAngle;

    private float mDelay;

    public void Init(float range, float damage, float delay)
    {
        InfoData.WeaponRange_Max = range;
        InfoData.BulletDmg = damage;
        mDelay = delay;
        // Noti add
        ObserverCenter.Instance.AddObserver(WaveEnd, GameManager.WAVE_END_KEY);

        // Random Angle
        mCurrentAngle = Random.Range(0f, 360f);
        
        mCTS = CTSManager.CancelAndReset(mCTS);
        SprinklerTask().Forget(); 
    }

    private async UniTask SprinklerTask()
    {
        AudioManager.Instance.PlayOneShotSFX(ESFXClip.TrapSet, transform);
        float time = InfoData.WeaponRange_Max / InfoData.BulletSpd;
        while (true)
        {
            await UniTask.WaitForSeconds(mDelay, cancellationToken : mCTS.Token);

            AudioManager.Instance.PlayOneShotSFX(ESFXClip.SpringklerFire, transform);
            //Angle change
            mCurrentAngle += Random.Range(8f, 12f);

            //Bullet Create
            GameManager.Instance.CreateBullet(
                InfoData,
                mFireTrs.position,
                new Vector3(0,0,mCurrentAngle),
                time
                );
            GameManager.Instance.CreateBullet(
                InfoData,
                mFireTrs.position,
                new Vector3(0, 0, mCurrentAngle + 180f),
                time
                );
        }
    }

    private void WaveEnd(Notification noti)
    {
        CTSManager.Cancel(mCTS);
        ObserverCenter.Instance.RemoveObserver(GameManager.WAVE_END_KEY, WaveEnd);
        GameObjectPool.ReturnObject(gameObject);
    }
}
