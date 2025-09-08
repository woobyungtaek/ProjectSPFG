using UnityEngine;

using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;

public class Trap : MonoBehaviour
{
    private static List<Trap> TrapList = new List<Trap>();
    [SerializeField] private CircleCollider2D mSenseCollider;
    [SerializeField] private DonutShaderController mSenseView;

    public static Trap GetTrap()
    {
        Trap instTrap = null;
        foreach (var trap in TrapList)
        {
            if (trap.IsActive) { continue; }
            instTrap = trap;
            break;
        }

        if (instTrap == null)
        {
            instTrap = TrapList[0];
        }
        TrapList.Remove(instTrap);
        TrapList.Add(instTrap);
        return instTrap;
    }

    public static void CreateTrap(int count, Trap prefab)
    {
        for (int index = TrapList.Count; index < count; ++index)
        {
            var inst = Instantiate(prefab);
            inst.IsActive = false;
            inst.gameObject.SetActive(false);
            TrapList.Add(inst);
        }
    }

    private CancellationTokenSource mCTS;

    public bool IsActive;

    private bool bExplosion;
    private float mExplosionSize;
    private float mDamage;
    private float mTime;

    public void Init(float time, float explosionSize, float damage, float senseSize)
    {
        IsActive = true;
        bExplosion = false;
        ObserverCenter.Instance.AddObserver(WaveEnd, GameManager.WAVE_END_KEY);

        mTime = time;
        mExplosionSize = explosionSize;
        mDamage = damage;

        mSenseCollider.radius = senseSize;
        mSenseView.SetMaxDistance(senseSize / mSenseView.transform.localScale.x);

        gameObject.SetActive(true);
        AudioManager.Instance.PlayOneShotSFX(ESFXClip.TrapSet, transform);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (bExplosion) { return; }
        bExplosion = true;
        mCTS = CTSManager.CancelAndReset(mCTS);
        TrapTask().Forget();
    }

    private async UniTask TrapTask()
    {
        await UniTask.WaitForSeconds(mTime, cancellationToken: mCTS.Token);
        GameManager.Instance.CreateExplosion(transform.position, mExplosionSize, mDamage);
        gameObject.SetActive(false);
        IsActive = false;
        //GameObjectPool.ReturnObject(gameObject);
    }

    private void WaveEnd(Notification noti)
    {
        CTSManager.Cancel(mCTS);
        gameObject.SetActive(false);
        IsActive = false;
        //GameObjectPool.ReturnObject(gameObject);
    }

}
