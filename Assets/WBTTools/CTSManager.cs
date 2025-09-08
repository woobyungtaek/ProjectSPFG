using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading;

using Cysharp.Threading.Tasks;

public static class CTSManager
{
    private static CancellationTokenSource BaseCTS = new CancellationTokenSource();
    private static CancellationTokenSource DisposeCTS = CancellationTokenSource.CreateLinkedTokenSource(BaseCTS.Token);

    public static void CancelAll()
    {
        CancelImmediately(BaseCTS);
        BaseCTS = new CancellationTokenSource();
    }

    public static CancellationTokenSource CancelAndReset(CancellationTokenSource cancelCTS, CancellationTokenSource baseCTS = null)
    {
        CancelImmediately(cancelCTS);
        return GetCTS(baseCTS);
    }

    public static CancellationTokenSource GetCTS(CancellationTokenSource baseCTS = null)
    {
        if (baseCTS == null) { return CancellationTokenSource.CreateLinkedTokenSource(BaseCTS.Token); }
        return CancellationTokenSource.CreateLinkedTokenSource(baseCTS.Token);
    }

    public static void Cancel(CancellationTokenSource cancelCTS)
    {
        if (cancelCTS == null) { return; }
        if (cancelCTS.IsCancellationRequested) { return; }
        if (!cancelCTS.Token.CanBeCanceled) { return; }
        cancelCTS.Cancel();
        Dispose(cancelCTS).Forget();
    }
    public static void CancelImmediately(CancellationTokenSource cancelCTS)
    {
        if (cancelCTS == null) { return; }
        if (cancelCTS.IsCancellationRequested) { return; }
        if (!cancelCTS.Token.CanBeCanceled) { return; }
        cancelCTS.Cancel();
        cancelCTS.Dispose();
    }

    private async static UniTaskVoid Dispose(CancellationTokenSource disposeCTS)
    {
        await UniTask.NextFrame(cancellationToken: DisposeCTS.Token);
        disposeCTS.Dispose();
    }
}
