using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.Video;



public class CartoonControlls : MonoBehaviour
{
    private AudioSource ButtonSound;
    [SerializeField] AudioClip ButtonClip;
    private float timer = 0;
    [SerializeField] private float delay;
    [SerializeField] GameObject PauseButton;
    [SerializeField] GameObject ResumeButton;
    [SerializeField] GameObject MainMenuButton;
    [SerializeField] VideoPlayer videoPlayer;
    [SerializeField] AudioSource localizedAudioSource;


    private string FirstStartCartoon = "First Start Cartoon";



    void Awake()
    {
        StartCoroutine(LoadSceneAfterDelay());
        StartCoroutine(FirstStartOfCartoon());
    }

    private void Start()
    {

        // Получаем компонент AudioSource из текущего объекта или создаем новый, если его нет
        ButtonSound = GetComponent<AudioSource>();
        if (ButtonSound == null)
        {
            ButtonSound = gameObject.AddComponent<AudioSource>();
        }

        if (PlayerPrefs.GetInt(FirstStartCartoon) == 1)
        {
            MainMenuButton.SetActive(true);
        }
        else MainMenuButton.SetActive(false);

    }

    public void Sound()

    {
        ButtonSound.clip = ButtonClip;
        ButtonSound.Play();

    }

    IEnumerator FirstStartOfCartoon()
    {
        yield return new WaitForSeconds(153f);
        PlayerPrefs.SetInt(FirstStartCartoon, 1);
    }

    IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitForSeconds(delay);

        if(PlayerPrefs.GetInt(FirstStartCartoon) == 1)
        {
            SceneManager.LoadScene("Main Menu");
        }

        else
            SceneManager.LoadScene("Credits");
    }

    
    public void MainMenuPressed()
    {
        SceneManager.LoadScene("Main Menu");
    }


    public void Pausepressed()
    {
        ResumeButton.SetActive(true);
        PauseButton.SetActive(false);
        videoPlayer.Pause();

        if (localizedAudioSource != null && localizedAudioSource.isPlaying)
        {
            localizedAudioSource.Pause();
        }

        Time.timeScale = 0;


    }

    public void Continuepressed()
    {
        ResumeButton.SetActive(false);
        PauseButton.SetActive(true);
        videoPlayer.Play();

        if (localizedAudioSource != null)
        {
            localizedAudioSource.UnPause(); 
        }


        Time.timeScale = 1;
    }
}