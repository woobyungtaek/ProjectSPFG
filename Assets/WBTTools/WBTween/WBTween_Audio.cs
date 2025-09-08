using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WBTWeen;

public class BTAudioSourceTween : TweenClass
{
    public enum EAudioTweenType
    {
        Volume = 0,
        Pitch
    }

    private static Queue<BTAudioSourceTween> TweenQueue = new Queue<BTAudioSourceTween>();
    public static BTAudioSourceTween GetTween(AudioSource source)
    {
        BTAudioSourceTween tween = null;

        if (TweenQueue.Count > 0)
        {
            tween = TweenQueue.Dequeue();
        }
        if (tween == null)
        {
            tween = new BTAudioSourceTween();
        }

        tween.Init(source);

        return tween;
    }

    private AudioSource mSource;

    private float mStart;
    private float mEnd;

    public EAudioTweenType TweenType
    {
        set
        {
            switch(value)
            {
                case EAudioTweenType.Volume:
                    mTweenFunc = Volum;
                    break;
                case EAudioTweenType.Pitch:
                    mTweenFunc = Pitch;
                    break;
            }
        }
    }

    public float From { set => mStart = value; }
    public float To { set => mEnd = value; }
    public float Duration { set => mDuration = value; }

    public void Init(AudioSource source)
    {
        mSource = source;

        mDelay = 0f;

        mStart = 0;
        mEnd = 0;

        mCurve = WBTween.EaseCurveArr[0];

        CTSManager.Cancel(mCTS);
        mCTS = null;

        mCompleteFunc = null;
        mStartFunc = null;
        mUpdateFunc = null;
    }
    protected override void ReturnQueue()
    {
        base.ReturnQueue();
        TweenQueue.Enqueue(this);
    }

    private void Volum(float value)
    {
        mSource.volume = mStart + (mEnd - mStart) * mCurve.Evaluate(value);
    }

    private void Pitch(float value)
    {
        mSource.pitch = mStart + (mEnd - mStart) * mCurve.Evaluate(value);
    }
}
