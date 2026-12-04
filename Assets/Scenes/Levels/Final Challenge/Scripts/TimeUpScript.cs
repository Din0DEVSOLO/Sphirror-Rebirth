using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeUpScript : MonoBehaviour
{
    private AudioSource ButtonSound;

    [SerializeField] AudioClip ButtonClip;

    public void Sound()
    {
        
        ButtonSound = GetComponent<AudioSource>();
    }

    public void RestartPressed()
    {
        SceneManager.LoadScene("Final Challenge");
        ButtonSound.clip = ButtonClip;
        ButtonSound.Play();
    }

    public void PageSpecialLevelPressed()
    {
        SceneManager.LoadScene("Page Special level");
        ButtonSound.clip = ButtonClip;
        ButtonSound.Play();
    }

    public void MainMenuPressed()
    {
        SceneManager.LoadScene("Main Menu");
        ButtonSound.clip = ButtonClip;
        ButtonSound.Play();
    }
}
