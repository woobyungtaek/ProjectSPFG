using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

public class PlayerInk : MonoBehaviour
{
    [SerializeField] private SpriteRenderer mInkSR;
    [SerializeField] private Transform mSizeTRS;

    private CancellationTokenSource mCTS;

    public void Init(Color32 inkColor, float size = 1f)
    {
        mCTS = CTSManager.CancelAndReset(mCTS);
        mInkSR.color = inkColor;
        mSizeTRS.localScale = new Vector3(size, size, 1f);
        DisableTask().Forget();
    }

    private async UniTask DisableTask()
    {
        await UniTask.WaitForFixedUpdate(cancellationToken : mCTS.Token);
        GameObjectPool.ReturnObject(gameObject);
    }
}
