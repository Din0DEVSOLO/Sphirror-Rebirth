using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuControll : MonoBehaviour
{
    private AudioSource ButtonSound;
    [SerializeField] AudioClip ButtonClip;
    [SerializeField] AudioClip Button2Clip;
    [SerializeField] AudioClip WarningSound;
    [SerializeField] AudioClip VolumeSound;
    [SerializeField] GameObject WP;
    [SerializeField] GameObject RP;
    [SerializeField] Scrollbar scrollbar;


    private void Start()
    {
        ButtonSound = GetComponent<AudioSource>();
        if (ButtonSound == null)
        {
            ButtonSound = gameObject.AddComponent<AudioSource>();
        }
    }

    public void TutorialPressed()
    {
        SceneManager.LoadScene("Tutorial");
    }

    public void Sound()
    {
        ButtonSound.clip = ButtonClip;
        ButtonSound.Play();
    }

    public void Sound2()
    {
        ButtonSound.clip = Button2Clip;
        ButtonSound.Play();
    }

    public void SoundWarning()
    {
        ButtonSound.clip = WarningSound;
        ButtonSound.Play();
    }

    public void Volume()
    {
        ButtonSound.clip = VolumeSound;
        ButtonSound.Play();
    }

    public void WarningPanel()
    {
        WP.SetActive(true);
        scrollbar.interactable = false;
    }

    public void HideWarningPanel()
    {
        WP.SetActive(false);
        scrollbar.interactable = true;
    }

    public void HideRPPanel()
    {
        RP.SetActive(false);
        scrollbar.interactable = true;
    }

    public void SettingsResetPressed() // For Settings Menu NOT for DEV!!!
    {
        // Сохраняем важные настройки игрока
        float volume = PlayerPrefs.GetFloat("Volume", 1f);
        int graphics = PlayerPrefs.GetInt("Graphics", 2);
        string language = PlayerPrefs.GetString("Language", "en");

        // Полная очистка всех ключей
        PlayerPrefs.DeleteAll();
        Debug.Log("ALL KEYS DELETED, кроме настроек игрока!");

        // Восстанавливаем сохранённые значения
        PlayerPrefs.SetFloat("Volume", volume);
        PlayerPrefs.SetInt("Graphics", graphics);
        PlayerPrefs.SetString("Language", language);

        PlayerPrefs.Save();

        // Отображаем панели
        RP.SetActive(true);
        WP.SetActive(false);
    }

    public void ExitPressed()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        Debug.Log("Exit pressed");
#else
        Application.Quit();
#endif
    }

    public void StagesPressed()
    {
        SceneManager.LoadScene("Stages");
    }

    public void CreditsPressed()
    {
        SceneManager.LoadScene("Credits");
    }

    public void CartoonPressed()
    {
        SceneManager.LoadScene("Cartoon");
    }
}
