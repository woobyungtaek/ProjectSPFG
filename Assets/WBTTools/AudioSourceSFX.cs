using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

[RequireComponent(typeof(AudioSource))]
public class AudioSourceSFX : MonoBehaviour
{
    [SerializeField] private AudioSource mAudioSource;
    private System.Action mEndCallback;

    private CancellationTokenSource mCTS;

    public void PlayOnShot(AudioClip clip, System.Action endCallback = null)
    {
        mAudioSource.PlayOneShot(clip);
        mEndCallback = endCallback;

        mCTS = CTSManager.CancelAndReset(mCTS);
        EndCheckCoroutine().Forget();
    }

    private async UniTask EndCheckCoroutine()
    {
        while (mAudioSource.isPlaying)
        {
            await UniTask.NextFrame(cancellationToken: mCTS.Token);
        }
        mEndCallback?.Invoke();
        GameObjectPool.ReturnObject(gameObject);
    }
}
