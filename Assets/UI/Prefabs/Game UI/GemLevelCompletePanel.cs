using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GemLevelCompletePanel : MonoBehaviour
{
    private AudioSource ButtonSound;

    [SerializeField] AudioClip ButtonClip;
    [SerializeField] private string SceneName;
    [SerializeField] TMP_Text ScoreText;
    [SerializeField] Image Gem; // Это подложка (белый круг) панели финала

    [Header("3D UI Настройки")]
    [SerializeField] private GameObject GemPikedInLevel; // Игровая 3D-панель в углу (Gem Display)
    [SerializeField] private GameObject GemDisplayFinishPanel; // ФИНАЛЬНАЯ 3D-панель (Raw Image на панели финала)

    public string GemEvent;

    private void Start()
    {
        ButtonSound = GetComponent<AudioSource>();

        if (ButtonSound == null)
        {
            ButtonSound = gameObject.AddComponent<AudioSource>();
        }

        if (ScoreText != null)
        {
            ScoreText.text = "" + GemScoreManager.scoreAmount;
        }

        // Если игрок собрал нужное количество кристаллов
        if (GemScoreManager.scoreAmount >= GemScoreManager.TargetGem)
        {
            // Исправлено: в Unity прозрачность задается от 0.0f до 1.0f
            Gem.color = new Color(Gem.color.r, Gem.color.g, Gem.color.b, 1f);

            // ВАРИАНТ 2: Прячем кристалл в углу экрана, чтобы он не просвечивал сквозь финал
            if (GemPikedInLevel != null)
            {
                GemPikedInLevel.SetActive(false);
            }

            // Включаем отображение кристалла на панели финала
            if (GemDisplayFinishPanel != null)
            {
                GemDisplayFinishPanel.SetActive(true);
            }

            PlayerPrefs.SetInt(GemEvent, 1);
            PlayerPrefs.Save();
        }
        else
        {
            // Если кристаллов не хватило, на панели финала 3D-модель тоже не должна показываться
            if (GemDisplayFinishPanel != null)
            {
                GemDisplayFinishPanel.SetActive(false);
            }
        }
    } // Исправлено: добавлена закрывающая скобка для метода Start

    public void Sound()
    {
        ButtonSound.clip = ButtonClip;
        ButtonSound.Play();
    }

    public void MainMenuPressed()
    {
        SceneManager.LoadScene("Main Menu");
    }

    public void StagePressed()
    {
        SceneManager.LoadScene("Stages");
    }

    public void BonusLevelsScenePressed()
    {
        SceneManager.LoadScene("Bonus Levels");
    }

    public void NextLevelPressed()
    {
        SceneManager.LoadScene(SceneName);
    }
}
