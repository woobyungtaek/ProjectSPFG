using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using WBTWeen;
using UnityEngine.Audio;

public class TutorialPopup : Popup
{
    [SerializeField] private Button mCloseButton;
    public override void Init()
    {
        //Cursor.visible = true;
        Time.timeScale = 0f;
        mCloseButton.onClick.RemoveAllListeners();
        mCloseButton.onClick.AddListener(OnClickedCloseButton);
        base.Init();
    }
    private void OnClickedCloseButton()
    {
        Time.timeScale = 1f;
        //Cursor.visible = false;
        ClosePopup();
    }

}
