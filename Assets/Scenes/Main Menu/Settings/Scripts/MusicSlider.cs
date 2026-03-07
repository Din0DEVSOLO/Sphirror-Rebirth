using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


public class MusicSlider : MonoBehaviour
{
    [SerializeField] AudioMixerGroup MusicSetting;
    
    private void Start()
    {
        GetComponentInChildren<Slider>().value = PlayerPrefs.GetFloat("MasterMusic", 1);
    }

    public void ChangeMusic(float volume)
    {
        MusicSetting.audioMixer.SetFloat("Music", Mathf.Lerp(-40, 0, volume));
        PlayerPrefs.SetFloat("MasterMusic", volume);
    }
}