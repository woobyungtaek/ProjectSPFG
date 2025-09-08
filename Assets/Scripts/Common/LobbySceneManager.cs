using UnityEngine;
using UnityEngine.UI;

public class LobbySceneManager : SceneSingleton<LobbySceneManager>
{
    [SerializeField] private Button mStartButton;
    [SerializeField] private Button mSettingButton;
    [SerializeField] private Button mExitButton;

    private void Start()
    {
        mStartButton.onClick.AddListener(OnClickedStartButton);
        mSettingButton.onClick.AddListener(OnClickedSettingButton);
        mExitButton.onClick.AddListener(OnClickedExitButton);
    }

    private void OnClickedStartButton()
    {
        SceneLoader.IsCreateByLobby = true;
        SceneLoader.Instance.LoadSceneByName("GameScene");
    }
    private void OnClickedSettingButton()
    {
        PopupManager.Instance.CreatePopupByName("SettingPopup");
    }
    private void OnClickedExitButton()
    {
        Application.Quit();
    }
}
