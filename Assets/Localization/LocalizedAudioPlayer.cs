using UnityEngine;
using UnityEngine.Localization.Settings;


public class LocalizedAudioPlayer : MonoBehaviour
{
    public AudioClip englishClip;
    public AudioClip russianClip;
    public AudioClip ukrainianClip;

    private AudioSource audioSource;

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        PlayLocalizedAudio(LocalizationSettings.SelectedLocale.Identifier.Code);
    }

    private void OnLocaleChanged(UnityEngine.Localization.Locale newLocale)
    {
        string localeCode = newLocale.Identifier.Code;
        PlayLocalizedAudio(localeCode);
    }

    void PlayLocalizedAudio(string localeCode)
    {
        AudioClip clipToPlay = null;

        switch (localeCode)
        {
            case "en":
                clipToPlay = englishClip;
                break;
            case "ru":
                clipToPlay = russianClip;
                break;
            case "uk":
                clipToPlay = ukrainianClip;
                break;
            default:
                clipToPlay = englishClip; // fallback
                break;
        }

        if (clipToPlay != null)
        {
            audioSource.clip = clipToPlay;
            audioSource.Play();
        }
    }
}