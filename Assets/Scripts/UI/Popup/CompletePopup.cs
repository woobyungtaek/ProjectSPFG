using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CompletePopup : Popup
{
    [SerializeField] private TextMeshProUGUI mScoreText;
    [SerializeField] private Button mRetryButton;
    [SerializeField] private Button mTitleButton;

    public override void Init()
    {
        mScoreText.text = $"{PlayRecordManager.Instance.TotalScore} p";
        mRetryButton.onClick.RemoveAllListeners();
        mRetryButton.onClick.AddListener(OnClickedRetryButton);
        mTitleButton.onClick.RemoveAllListeners();
        mTitleButton.onClick.AddListener(OnClickedTitleButton);
        base.Init();
    }

    private void OnClickedRetryButton()
    {
        ClosePopup();
        GameManager.Instance.SetGameState(EGameState.BreakTime);
    }
    private void OnClickedTitleButton()
    {
        ClosePopup();
        GameManager.Instance.MoveLobbyScene();
    }
}
