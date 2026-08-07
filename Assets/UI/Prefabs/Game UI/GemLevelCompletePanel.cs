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

        // НАСТРОЙКА ДЛЯ ИГРЫ (Начальное состояние)
        if (GemScoreManager.scoreAmount < GemScoreManager.TargetGem)
        {
            // Если кристаллов НЕТ, делаем картинку полностью прозрачной, чтобы не было черного квадрата
            if (GemPikedInLevel != null)
            {
                RawImage img = GemPikedInLevel.GetComponent<RawImage>();
                if (img != null) img.color = new Color(1f, 1f, 1f, 0f); // Альфа на 0
            }

            if (GemDisplayFinishPanel != null)
            {
                GemDisplayFinishPanel.SetActive(false);
            }

            // Оставляем подложку финала полупрозрачной/выключенной
            if (Gem != null) Gem.color = new Color(Gem.color.r, Gem.color.g, Gem.color.b, 0f);
        }
        // НАСТРОЙКА ДЛЯ ПОБЕДЫ (Когда кристаллы собраны)
        else if (GemScoreManager.scoreAmount >= GemScoreManager.TargetGem)
        {
            // Включаем подложку финала на максимум
            if (Gem != null) Gem.color = new Color(Gem.color.r, Gem.color.g, Gem.color.b, 1f);

            // Полностью убираем игровой UI из угла
            if (GemPikedInLevel != null) GemPikedInLevel.SetActive(false);

            // Включаем отображение кристалла на панели финала
            if (GemDisplayFinishPanel != null)
            {
                GemDisplayFinishPanel.SetActive(true);
                RawImage img = GemDisplayFinishPanel.GetComponent<RawImage>();
                if (img != null) img.color = new Color(1f, 1f, 1f, 1f); // Убеждаемся, что он виден
            }

            PlayerPrefs.SetInt(GemEvent, 1);
            PlayerPrefs.Save();
        }
    }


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
