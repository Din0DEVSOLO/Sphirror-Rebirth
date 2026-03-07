using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SFXSlider : MonoBehaviour
{
    [SerializeField] AudioMixerGroup SFXSetting;

    private void Start()
    {
        GetComponentInChildren<Slider>().value = PlayerPrefs.GetFloat("MasterSFX", 1);
    }

    public void ChangeVolume(float volume)
    {
        SFXSetting.audioMixer.SetFloat("SFX", Mathf.Lerp(-40, 0, volume));
        PlayerPrefs.SetFloat("MasterSFX", volume);
    }
}
