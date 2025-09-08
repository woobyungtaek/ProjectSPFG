using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class CardViewUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TextMeshProUGUI mNameText;
    [SerializeField] private Image mIconImage;
    [SerializeField] private Image mSubIconImage;
    [SerializeField] private Button mSelectButton;

    // info
    private ICardViewInfo mCardViewInfo;

    // func
    private System.Action<string> mDescFunc;

    // UpgradeInfo(Stat)
    public void Init(ICardViewInfo viewInfo, System.Action<string> descFunc, Sprite subIcon)
    {
        mDescFunc = descFunc;
        mCardViewInfo = viewInfo;

        mIconImage.sprite = mCardViewInfo.GetIconSprite;
        mSubIconImage.gameObject.SetActive(subIcon != null);
        mSubIconImage.sprite = subIcon;

        mNameText.text = mCardViewInfo.GetName;

        mSelectButton.onClick.RemoveAllListeners();
        mSelectButton.onClick.AddListener(OnClickedSelectButton);
    }
    private void OnClickedSelectButton()
    {
        mCardViewInfo.OnClickFunc();
        ObserverCenter.Instance.SendNotification(CardSelectInnerPopup.SELECT_END_KEY);
    }

    // Common
    public void OnPointerEnter(PointerEventData eventData)
    {
        mDescFunc?.Invoke(mCardViewInfo.GetDesc);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        mDescFunc?.Invoke(null);
    }
}


public interface ICardViewInfo
{
    public string GetName { get; }
    public string GetDesc { get; }
    public Sprite GetIconSprite { get; }

    public SkillUpgradeData[] GetUpgradeData { get; }
    public int[] GetUpgradeCountArr{ get; }


    public void OnClickFunc();
}