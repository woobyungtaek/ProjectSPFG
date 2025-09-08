using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [Header("HP")]
    [SerializeField] private Image mHpViewImage;
    [SerializeField] private TextMeshProUGUI mHpValueText;

    [Header("Ink")]
    [SerializeField] private Image mInkFillImage;
    [SerializeField] private TextMeshProUGUI mInkValueText;

    [Header("Score")]
    [SerializeField] private TextMeshProUGUI mScoreText;

    [Header("Time")]
    public string TimeStrFormat;
    [SerializeField] private TextMeshProUGUI mTimeText;

    [Header("Egg Count")]
    [SerializeField] private EggCountUI mEggCountUI;

    [Header("SkillUI")]
    [SerializeField] private SkillUI mSubUI;
    [SerializeField] private SkillUI mSpecialUI;

    [Header("SkillUI")]
    [SerializeField] private TextMeshProUGUI mWaveText;

    [Header("Setting")]
    [SerializeField] private Button mSettingButton;

    [Header("Tuto")]
    [SerializeField] private Button mTutoButton;

    private float mCurrentHP;
    private float mMaxHP;
    private float mCurrentInk;
    private float mMaxInk;

    public void Init(Color inkColor)
    {
        mInkFillImage.color = inkColor;

        (MVC_Controller.GetTargetData(PlayerController.PLAYER_HP_KEY) as MVC_Data<float>).Add(RefreshHpView);
        (MVC_Controller.GetTargetData(PlayerController.PLAYER_MAX_HP_KEY) as MVC_Data<float>).Add(RefreshMaxHpView);
        (MVC_Controller.GetTargetData(PlayerController.PLAYER_INK_KEY) as MVC_Data<float>).Add(RefreshInkView);
        (MVC_Controller.GetTargetData(PlayerController.PLAYER_MAX_INK_KEY) as MVC_Data<float>).Add(RefreshMaxInkView);

        (MVC_Controller.GetTargetData(PlayRecordManager.SCORE_KEY) as MVC_Data<int>).Add(RefreshScoreText);
        (MVC_Controller.GetTargetData(GameManager.PROGRESS_TIME_KEY) as MVC_Data<float>).Add(RefreshScoreText);

        (MVC_Controller.GetTargetData(GameManager.WAVE_CHANGE) as MVC_Data<int>).Add(RefreshWaveText);

        mSubUI.Init(SubInfo.COOLTIME_KEY, SubInfo.COUNT_KEY);
        mSpecialUI.Init(SpecialInfo.COOLTIME_KEY, SpecialInfo.COUNT_KEY);

        mEggCountUI.Init();

        mSettingButton.onClick.RemoveAllListeners();
        mSettingButton.onClick.AddListener(OnClickedSettingButton);

        mTutoButton.onClick.RemoveAllListeners();
        mTutoButton.onClick.AddListener(OnClickedTutorialButton);
    }

    public void Clear()
    {
        mSubUI.gameObject.SetActive(false);
        mSpecialUI.gameObject.SetActive(false);
    }

    // SkillUI
    public void SetSkillUI(ref SubInfo subInfo)
    {
        mSubUI.gameObject.SetActive(true);
        mSubUI.SetInfo(ref subInfo);
    }
    public void SetSkillUI(ref SpecialInfo specialInfo)
    {
        mSpecialUI.gameObject.SetActive(true);
        mSpecialUI.SetInfo(ref specialInfo);
    }

    //Hp
    public string HPStr => $"({mCurrentHP}/{mMaxHP})";
    private void RefreshHpView(float hp)
    {
        mCurrentHP = hp;
        mHpViewImage.fillAmount = mCurrentHP / mMaxHP;
        mHpValueText.text = HPStr;
    }
    private void RefreshMaxHpView(float maxHp)
    {
        mMaxHP = maxHp;
        mHpViewImage.fillAmount = mCurrentHP / mMaxHP;
        mHpValueText.text = HPStr;
    }

    // Ink
    private string InkStr => $"{mInkFillImage.fillAmount:p0}";
    private void RefreshInkView(float ink)
    {
        mCurrentInk = ink;
        mInkFillImage.fillAmount = mCurrentInk / mMaxInk;
        mInkValueText.text = InkStr;
    }
    private void RefreshMaxInkView(float maxInk)
    {
        mMaxInk = maxInk;
        mInkFillImage.fillAmount = mCurrentInk / mMaxInk;
        mInkValueText.text = InkStr;
    }

    // Score
    private void RefreshScoreText(int score)
    {
        mScoreText.text = $"SCORE : {score}";
    }

    // Time
    private void RefreshScoreText(float time)
    {
        mTimeText.text = string.Format(TimeStrFormat, time);
    }

    // Wave
    private void RefreshWaveText(int wave)
    {
        mWaveText.text = $"Wave : ({wave + 1}/{GameManager.MAX_WAVE})";
    }

    private void OnClickedSettingButton()
    {
        PopupManager.Instance.CreatePopupByName("SettingPopup");
    }
    private void OnClickedTutorialButton()
    {
        PopupManager.Instance.CreatePopupByName("TutorialPopup");
    }
}
