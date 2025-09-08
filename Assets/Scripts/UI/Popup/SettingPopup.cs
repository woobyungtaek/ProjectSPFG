using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using WBTWeen;
using UnityEngine.Audio;

public class SettingPopup : Popup
{
    [Space(10)]

    [SerializeField] private Button mCloseButton0;
    [SerializeField] private Button mCloseButton1;
    [SerializeField] private Button mLobbyButton;

    [SerializeField] private VolumeController mSFX;
    [SerializeField] private VolumeController mBGM;

    //[SerializeField] private bool mCursorOn = true;

    public override void Init()
    {

        Time.timeScale = 0f;

        mCloseButton0.onClick.RemoveAllListeners();
        mCloseButton1.onClick.RemoveAllListeners();
        mLobbyButton.onClick.RemoveAllListeners();

        mCloseButton0.onClick.AddListener(OnClickedCloseButton);
        mCloseButton1.onClick.AddListener(OnClickedCloseButton);
        mLobbyButton.onClick.AddListener(OnClickedTitleButton);

        mSFX.Init();
        mBGM.Init();

        base.Init();
    }

    private void OnClickedCloseButton()
    {
        Time.timeScale = 1f;
        //Cursor.visible = mCursorOn;
        ClosePopup();
    }

    private void OnClickedTitleButton()
    {
        //Cursor.visible = true;
        ClosePopup();
        GameManager.Instance.MoveLobbyScene();
    }

    public override bool ClosePopup(bool bCloseAniPlay = false, bool bDestroy = false)
    {
        return base.ClosePopup(bCloseAniPlay, bDestroy);
    }
}
