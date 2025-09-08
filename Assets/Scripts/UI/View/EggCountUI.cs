using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EggCountUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI mEggCountText;

    public void Init()
    {
        (MVC_Controller.GetTargetData(PlayRecordManager.EGG_COUNT_KEY) as MVC_Data<int>).Add(RefreshEggCountText);
    }

    // Egg Count
    private void RefreshEggCountText(int count)
    {
        mEggCountText.text = $"{count}";
    }
}
