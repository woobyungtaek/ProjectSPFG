using UnityEngine;
using WBTWeen;

public enum ESFXClip
{
    PlayerFire,
    PlayerMoveWalk,
    PlayerMoveInkling,
    PlayerHit,
    PlayerDive,

    Explosion,

    TriangleBombFire,
    SpringklerFire,
    TrapSet,

    MultiMissileFire,
    SharkMove,
    MegaphoneFire,

    EggDrop,
    EggPickup,

    SalmonAttack,
    SalmonHit,
    SalmonCreate,

    KumaVoice,

    Max
}

public class AudioManager : SceneSingleton<AudioManager>
{
    [Header("SFX")]
    [SerializeField] private AudioClip[] mSFXAudioClip = new AudioClip[(int)ESFXClip.Max];
    [SerializeField] private AudioSourceSFX mAudioSourceSFXPrefab;

    [Header("BGM")]
    [SerializeField] private AudioClip[] mBGMAudioClip = new AudioClip[2];
    [SerializeField] private AudioSource mBGMSource;
    [SerializeField] private BTAudioSourceTween mTween;

    public AudioClip GetSFX(ESFXClip sfx)
    {
        return mSFXAudioClip[(int)sfx];
    }

    public void PlayOneShotSFX(ESFXClip sfx, Transform posTRS)
    {
        var inst = GameObjectPool.Instantiate<AudioSourceSFX>(mAudioSourceSFXPrefab.gameObject);
        if (posTRS != null)
        {
            inst.transform.position = posTRS.position;
        }
        inst.PlayOnShot(mSFXAudioClip[(int)sfx]);
    }

    public void PlayBGM(int index, bool bLoop, float volume, float duration)
    {
        mBGMSource.clip = mBGMAudioClip[index];
        mBGMSource.loop = bLoop;
        mBGMSource.volume = volume;

        if (mTween != null) { mTween.Stop(); }
        mTween = mBGMSource.Volum(0, volume, duration);
        mBGMSource.Play();
    }

    public void StopBGM(bool bImmediately, float duration = 0f)
    {
        if (bImmediately)
        {
            mBGMSource.Stop();
        }
        else
        {
            if (mTween != null) { mTween.Stop(); }
            mTween = mBGMSource.Volum(mBGMSource.volume, 0, duration);
            mTween.OnComplete(mBGMSource.Stop);
        }
    }
}
