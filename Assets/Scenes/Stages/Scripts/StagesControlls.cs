using UnityEngine;
using UnityEngine.SceneManagement;

public class StagesControlls : MonoBehaviour
{
    private AudioSource ButtonSound;
    [SerializeField] AudioClip ButtonClip;
    [SerializeField] AudioClip Button2Clip;
    [SerializeField] GameObject WP;
    [SerializeField] GameObject RP;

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

    public void BonuLevelsScenePressed()
    {
        SceneManager.LoadScene("Bonus Levels");
    } 

    public void PageSpecialLevelPressed()
    {
        SceneManager.LoadScene("Page Special level");
    }

    public void TestLevelPressed()
    {
        SceneManager.LoadScene("Prefab Level");
    }

    public void GemLevelPressed()
    {
        SceneManager.LoadScene("Prefab Bonus Level");
    }
}
