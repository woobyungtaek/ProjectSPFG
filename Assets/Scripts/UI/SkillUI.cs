using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillUI : MonoBehaviour
{
    [SerializeField] private Image mIconImage;
    [SerializeField] private Image mDimmedImage;

    [SerializeField] private TextMeshProUGUI mCooltimeText;
    [SerializeField] private TextMeshProUGUI mCountText;

    private float mMaxCooltime;
    private int mMaxCount;

    public void Init(string coolTimeKey, string countKey)
    {
        (MVC_Controller.GetTargetData(coolTimeKey) as MVC_Data<float>).Add(RefreshCooltime);
        (MVC_Controller.GetTargetData(countKey) as MVC_Data<int>).Add(RefreshCount);
    }

    public void SetInfo(ref SubInfo subInfo)
    {
        mIconImage.sprite = subInfo.IconSprite;
        mMaxCooltime = subInfo.Cooltime;
        mMaxCount = subInfo.Count;

        mCountText.gameObject.SetActive(subInfo.IsUseCount);
        mDimmedImage.gameObject.SetActive(mMaxCooltime > 0);
    }
    public void SetInfo(ref SpecialInfo specialInfo)
    {
        mIconImage.sprite = specialInfo.IconSprite;
        mMaxCooltime = specialInfo.Cooltime;
        mMaxCount = specialInfo.Count;

        mCountText.gameObject.SetActive(specialInfo.IsUseCount);
        mDimmedImage.gameObject.SetActive(mMaxCooltime > 0);
    }

    private void RefreshCooltime(float value)
    {
        mCooltimeText.gameObject.SetActive(value > 0);

        mCooltimeText.text = $"{value:0}";
        mDimmedImage.fillAmount = value / mMaxCooltime;
    }

    private void RefreshCount(int value)
    {
        mCountText.text = $"{mMaxCount - value}";
    }
}
