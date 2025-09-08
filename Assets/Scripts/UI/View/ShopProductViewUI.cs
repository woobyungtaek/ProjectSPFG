using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ShopProductViewUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TextMeshProUGUI mNameText;
    [SerializeField] private Image mIconImage;
    [SerializeField] private Button mBuyButton;
    [SerializeField] private TextMeshProUGUI mPriceText;

    private ShopPopup mCurrentShopPopup;

    private ShopProductInfo mCurrentProductInfo;
    private int mPrice;

    public void Init(ShopPopup popup, ShopProductInfo productInfo)
    {
        mCurrentShopPopup = popup;
        mCurrentProductInfo = productInfo;
        mIconImage.sprite = mCurrentProductInfo.IconSprite;

        mNameText.text = productInfo.Name;
        RefreshInfo();

        mBuyButton.onClick.RemoveAllListeners();
        mBuyButton.onClick.AddListener(OnClickedBuyButton);
    }

    private void RefreshInfo()
    {
        mPrice = mCurrentProductInfo.CurrentPrice;
        mPriceText.text = $"{mPrice}";
    }

    private void OnClickedBuyButton()
    {
        // Price Check
        if (!PlayRecordManager.Instance.ConsumeEgg(mPrice))
        {
            mCurrentShopPopup.SetInfoText("금액이 부족하군...");
            return;
        }

        switch (mCurrentProductInfo.ProductType)
        {
            case EShopProductType.HPRecover:
                var notiArgs = new PlayerNotiArgs(mCurrentProductInfo.Value_0);
                ObserverCenter.Instance.SendNotification(PlayerController.HP_RECOVER_KEY, notiArgs);
                break;
            case EShopProductType.CardDraw:
                mCurrentShopPopup.OnBuyUpgradeCard();
                break;
        }

        PlayRecordManager.Instance.IncreaseCountByShopProductCount(mCurrentProductInfo.ProductType);
        RefreshInfo();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (mCurrentShopPopup == null) { return; }
        mCurrentShopPopup.SetInfoText(string.Format(mCurrentProductInfo.Desc, mCurrentProductInfo.Value_0,GameManager.Instance.HPStr));
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (mCurrentShopPopup == null) { return; }
        mCurrentShopPopup.SetInfoText(null);
    }
}
