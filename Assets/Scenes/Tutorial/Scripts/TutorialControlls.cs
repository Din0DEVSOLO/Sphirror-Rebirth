using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialControlls : MonoBehaviour
{
    private AudioSource ButtonSound;
    [SerializeField] AudioClip ButtonClip;
    [SerializeField] AudioClip Button2Clip;

    private void Start()
    {

        // Получаем компонент AudioSource из текущего объекта или создаем новый, если его нет
        ButtonSound = GetComponent<AudioSource>();
        if (ButtonSound == null)
        {
            ButtonSound = gameObject.AddComponent<AudioSource>();
        }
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

    public void MainMenuPressed()
    {
        SceneManager.LoadScene("Main Menu");
    }

}