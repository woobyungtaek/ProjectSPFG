using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class CardSelectInnerPopup : MonoBehaviour
{
    public static readonly string SELECT_END_KEY = "SELECT_END_KEY";

    [SerializeField] private GameObject mCardSelectPanel;
    [SerializeField] private CardViewUI[] mCardViewUIArr = new CardViewUI[3];
    [SerializeField] private TextMeshProUGUI mTitleText;

    private void Start()
    {
        ObserverCenter.Instance.AddObserver(Close, SELECT_END_KEY);
    }

    public void Init(System.Action<string> descFunc, List<ICardViewInfo> viewList, string titleStr = "", Sprite subIcon = null)
    {
        mTitleText.text = titleStr;

        // View
        for (int index = 0; index < mCardViewUIArr.Length; ++index)
        {
            mCardViewUIArr[index].gameObject.SetActive(false);
        }
        for (int index = 0; index < viewList.Count; ++index)
        {
            mCardViewUIArr[index].gameObject.SetActive(true);
            mCardViewUIArr[index].Init(viewList[index], descFunc, subIcon);
        }

        gameObject.SetActive(true);
    }
    public void Init(System.Action<string> descFunc, ICardViewInfo[] viewArr, Sprite subIcon = null)
    {
        // View
        for (int index = 0; index < viewArr.Length; ++index)
        {
            mCardViewUIArr[index].Init(viewArr[index], descFunc, subIcon);
        }

        gameObject.SetActive(true);
    }

    public void Close(Notification noti = null)
    {
        gameObject.SetActive(false);
    }
}
