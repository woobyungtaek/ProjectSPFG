using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Audio;

public class VolumeController : MonoBehaviour
{
    [SerializeField] private string mKey;
    [SerializeField] private TextMeshProUGUI mVolumeText;
    [SerializeField] private Slider mVolumeSlider;
    [SerializeField] private AudioMixerGroup mAudioGroup;

    public void Init()
    {
        mAudioGroup.audioMixer.GetFloat(mKey, out float currrentVolume);
        mVolumeSlider.value = currrentVolume;
        mVolumeText.text = $"{currrentVolume + 50:00}";

        if(!PlayerPrefs.HasKey(mKey))
        {
            PlayerPrefs.SetFloat(mKey, mVolumeSlider.value);
        }
        else
        {
            var volume = PlayerPrefs.GetFloat(mKey);
            mAudioGroup.audioMixer.SetFloat(mKey, volume);
            mVolumeSlider.value = volume;
            mVolumeText.text = $"{volume + 50:00}";
        }
    }

    public void OnValueChange()
    {
        float volume = mVolumeSlider.value;

        mAudioGroup.audioMixer.SetFloat(mKey, volume);
        mVolumeText.text = $"{volume + 50:00}";
        PlayerPrefs.SetFloat(mKey, mVolumeSlider.value);
    }
}
