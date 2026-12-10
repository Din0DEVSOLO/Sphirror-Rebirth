using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseScript : MonoBehaviour
{
    private AudioSource ButtonSound;
    [SerializeField] AudioClip ButtonClip;
    private AudioSource ButtonSound2;
    private float timer = 0;
    [SerializeField] bool ispuse;
    [SerializeField] bool guipuse;
    [SerializeField] GameObject PausePanel;
    [SerializeField] GameObject SettingsPanel;

    public string LevelTabKey;


    private void Start()
    {

        // Получаем компонент AudioSource из текущего объекта или создаем новый, если его нет
        ButtonSound = GetComponent<AudioSource>();
        if (ButtonSound == null)
        {
            ButtonSound = gameObject.AddComponent<AudioSource>();
        }

        ButtonSound2 = GetComponent<AudioSource>();
        if (ButtonSound2 == null)
        {
            ButtonSound2 = gameObject.AddComponent<AudioSource>();
        }
    }

    public void Sound()

    {
        ButtonSound.clip = ButtonClip;
        ButtonSound.Play();

    }

    public void LevelMenuPressed()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Level Menu");
        PlayerPrefs.DeleteKey(LevelTabKey);
    }

    public void PageSpeciallevelPressed()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Page Special level");
        PlayerPrefs.DeleteKey(LevelTabKey);
    }

    public void BonusLevelsScenePressed()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Bonus Levels");
        PlayerPrefs.DeleteKey(LevelTabKey);
    }

    public void SettingsPressed()
    {
        SettingsPanel.SetActive(true);
    }

    public void QuitFromSettings()
    {
        SettingsPanel.SetActive(false);
    }


    public void Pausepressed()
    {
        PausePanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void Continuepressed()
    {
        PausePanel.SetActive(false);
        Time.timeScale = 1;
    }
}
