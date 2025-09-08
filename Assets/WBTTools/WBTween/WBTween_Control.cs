using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace WBTWeen
{
    public class TweenClass
    {
        protected AnimationCurve mCurve;

        protected CancellationTokenSource mCTS;

        protected System.Action<float> mTweenFunc;
        protected System.Action<float> mUpdateFunc;
        protected System.Action mCompleteFunc;
        protected System.Action mStartFunc;

        protected float mDuration;
        protected float mDelay;

        protected int mLoopCount;

        protected async UniTask TweenBasicFunc()
        {
            // 긴가민가한데... 일단 1프레임 쉬고 들어간다.
            await UniTask.NextFrame(cancellationToken: mCTS.Token);

            // 시작 메서드 실행
            mStartFunc?.Invoke();

            float time = 0f;
            float value = 0f;

            //>> 딜레이
            if (mDelay > 0f)
            {
                while (value < 1f)
                {
                    time += Time.deltaTime;
                    value = time / mDelay;
                    await UniTask.NextFrame(cancellationToken: mCTS.Token);
                }
            }

            //>> 동작
            time = 0f;
            value = 0f;
            while (true)
            {
                // Pause가 걸리면 어케 처리해야 할까. deltatime을 따로 변수로해서 0으로 만들거나
                // 아예 bool로 처리하거나
                time += Time.deltaTime;
                value = time / mDuration;

                // 실행할 함수
                mTweenFunc?.Invoke(value);
                mUpdateFunc?.Invoke(value);
                if (value < 1f)
                {
                    await UniTask.NextFrame(cancellationToken: mCTS.Token);
                }
                else
                {
                    value = 0;
                    time = 0f;
                    if (mLoopCount == -1) { continue; }
                    if (mLoopCount == 0) { break; }
                    mLoopCount -= 1;
                }
            }

            //>> 끝            
            // 끝 메서드 실행
            mCompleteFunc?.Invoke();

            // 반환 처리
            ReturnQueue();
        }

        public TweenClass OnComplete(System.Action complete)
        {
            mCompleteFunc = complete;
            return this;
        }
        public TweenClass OnUpdate(System.Action<float> update)
        {
            mUpdateFunc = update;
            return this;
        }
        public TweenClass OnStart(System.Action start)
        {
            mStartFunc = start;
            return this;
        }
        public TweenClass SetEase(AnimationCurve ease)
        {
            mCurve = ease;
            return this;
        }
        public TweenClass SetDelay(float delay)
        {
            mDelay = delay;
            return this;
        }
        public TweenClass SetLoop(int loopCount = -1)
        {
            mLoopCount = loopCount;
            return this;
        }

        public void Play()
        {
            mCTS = CTSManager.CancelAndReset(mCTS);
            TweenBasicFunc().Forget();
        }
        public void Stop()
        {
            ReturnQueue();
        }

        protected virtual void ReturnQueue()
        {
            CTSManager.Cancel(mCTS);
            mCTS = null;
        }
    }

}
