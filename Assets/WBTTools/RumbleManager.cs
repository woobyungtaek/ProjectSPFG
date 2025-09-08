using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class RumbleManager
{
    private static Gamepad mCurrentPad;

    private static CancellationTokenSource mCTS;

    public static void RumbleStart(float low, float high, float duration)
    {
        mCurrentPad = Gamepad.current;
        if (mCurrentPad == null) { return; }

        mCurrentPad.SetMotorSpeeds(low, high);

        mCTS = CTSManager.CancelAndReset(mCTS);
        RumbleStopTask(duration).Forget();
    }

    public static async UniTask RumbleStopTask(float duration)
    {
        await UniTask.WaitForSeconds(duration, true, cancellationToken: mCTS.Token);
        mCurrentPad.SetMotorSpeeds(0f, 0f);
    }

}
