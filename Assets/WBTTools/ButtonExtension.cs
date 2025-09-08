using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class ButtonExtension : Button
{
    private ButtonClickedEvent instPressed = new ButtonClickedEvent();
    private ButtonClickedEvent instUp = new ButtonClickedEvent();
    private ButtonClickedEvent instDown = new ButtonClickedEvent();
    public ButtonClickedEvent onPressed { get => instPressed; }
    public ButtonClickedEvent onUp { get => instUp; }
    public ButtonClickedEvent onDown { get => instDown; }

    protected bool isPressed = false;
    public override void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        onDown?.Invoke();
        base.OnPointerDown(eventData);
    }
    public override void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        onUp?.Invoke();
        base.OnPointerUp(eventData);
    }

    // need change : 키 바인딩은 추후 과제, 우선 버튼으로 동작하게 만들어야한다. 
    protected virtual bool InputKey() { return false; }
    protected void StartUpdateTask()
    {
        UpdateTask().Forget();
    }
    private async UniTask UpdateTask()
    {
        while(true)
        {
            await UniTask.NextFrame();
            InputKey();
        }
    }

    // 초기화
    public void ClearAllEvent()
    {
        onClick.RemoveAllListeners();
        onPressed.RemoveAllListeners();
        onUp.RemoveAllListeners();
        onDown.RemoveAllListeners();
    }
}
