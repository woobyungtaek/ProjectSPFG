using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using WBTWeen;

public class ShopPopup : Popup
{
    private static readonly string INNERPOPUP_TITLE_UPGRADE = "카드를 선택하세요.";
    private static readonly string INNERPOPUP_TITLE_SUPPLY = "쿠마의 보급품";

    [Header("ShopPopup")]
    [SerializeField] private Button mCloseButton;
    [SerializeField] private EggCountUI mEggCountUI;

    [Header("Sell")]
    [SerializeField] private ShopProductInfos mProductInfos;
    [SerializeField] private ShopProductViewUI[] mProductViewUIArr = new ShopProductViewUI[2];

    [Header("Info")]
    [SerializeField] private TextMeshProUGUI mInfoText;
    [SerializeField] private Transform mIllustTrs;
    [SerializeField] private AnimationCurve mJumpCurve;
    [SerializeField] private AnimationCurve mSpinCurve;

    private Vector3 mAngle = new Vector3(0, 0, 15f);

    [Header("Card Select inner Popup")]
    [SerializeField] private CardSelectInnerPopup mCardSelectInnerPopup;

    private List<EUpgreadeType> mRandomSelectList = new List<EUpgreadeType>();
    private List<ICardViewInfo> mCardViewList = new List<ICardViewInfo>();

    public override void Init()
    {
        mCloseButton.onClick.RemoveAllListeners();
        mCloseButton.onClick.AddListener(OnClickedCloseButton);

        mEggCountUI.Init();
        InitProductViewUI();

        // CurrentWave 5, 10 인경울 (4, 9를 클리어 한경우)
        if (GameManager.Instance.IsOpenSub)
        {
            mCardViewList.Clear();
            foreach (var data in GameManager.Instance.GetSubInfoArr)
            {
                mCardViewList.Add(data);
            }
            mCardSelectInnerPopup.Init(SetInfoText, mCardViewList, INNERPOPUP_TITLE_SUPPLY);
        }
        else if (GameManager.Instance.IsOpenSpecial)
        {
            mCardViewList.Clear();
            foreach (var data in GameManager.Instance.GetSpecialInfoArr)
            {
                mCardViewList.Add(data);
            }
            mCardSelectInnerPopup.Init(SetInfoText, mCardViewList, INNERPOPUP_TITLE_SUPPLY);
        }
        // 서브 업그레이드
        else if (GameManager.Instance.IsSubUpgrade)
        {
            SkillUpgradeView(GameManager.Instance.GetSubInfo);
        }
        // 스페셜 업그레이드
        else if (GameManager.Instance.IsSpecialUpgrade)
        {
            SkillUpgradeView(GameManager.Instance.GetSpecialInfo);
        }
        else
        {
            mCardSelectInnerPopup.Close();
        }

        base.Init();
    }

    private void SkillUpgradeView(ICardViewInfo info)
    {
        mCardViewList.Clear();


        var upgradeData = info.GetUpgradeData;
        var upgradeCountArr = info.GetUpgradeCountArr;
        for (int index = 0; index < upgradeData.Length; ++index)
        {
            if (upgradeCountArr[index] >= upgradeData[index].MaxCount) { continue; }
            mCardViewList.Add(upgradeData[index]);
        }

        while (mCardViewList.Count > 2)
        {
            int rndIndex = Random.Range(0, mCardViewList.Count);
            mCardViewList.RemoveAt(rndIndex);
        }

        mCardSelectInnerPopup.Init(SetInfoText, mCardViewList, INNERPOPUP_TITLE_SUPPLY, info.GetIconSprite);
    }

    private void InitProductViewUI()
    {
        for (int index = 0; index < mProductViewUIArr.Length; ++index)
        {
            mProductViewUIArr[index].Init(this, mProductInfos.ShopProductInfoList[index]);
        }
    }

    private void OnClickedCloseButton()
    {
        ClosePopup();
        GameManager.Instance.SetGameState(EGameState.BreakTime);
    }


    // External Call
    public void SetInfoText(string info)
    {
        mInfoText.text = info;

        if (string.IsNullOrEmpty(info)) { return; }

        GameManager.Instance.PlayUISoundSFX(ESFXClip.KumaVoice);
        mIllustTrs.LocalEulerAngles(Vector3.zero, mAngle, 0.25f).SetEase(mSpinCurve);
    }

    public void OnBuyUpgradeCard()
    {
        mCardViewList.Clear();
        PlayRecordManager.Instance.CreateRandomUpgradeList(3, ref mRandomSelectList);

        var gameManager = GameManager.Instance;
        foreach (var upgradeType in mRandomSelectList)
        {
            mCardViewList.Add(gameManager.GetUpgradeInfoByType(upgradeType));
        }

        mCardSelectInnerPopup.Init(SetInfoText, mCardViewList, INNERPOPUP_TITLE_UPGRADE);
    }
}
