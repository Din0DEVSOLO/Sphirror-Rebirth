using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelCompletePanel : MonoBehaviour
{
    private AudioSource ButtonSound;

    [SerializeField] private AudioClip ButtonClip;
    [SerializeField] private string SceneName;
    [SerializeField] private TMP_Text ScoreText;

    [Header("Звезды (Перетащить 4 объекта по порядку: Бронза, Серебро, Золото, Платина)")]
    [SerializeField] private Image[] star;

    public string StarsInLevel;

    private void Start()
    {
        // Инициализация звука
        ButtonSound = GetComponent<AudioSource>();
        if (ButtonSound == null)
        {
            ButtonSound = gameObject.AddComponent<AudioSource>();
        }

        // Вызываем инициализацию панели. 
        // Если панель открывается программно в конце игры, этот метод лучше вызывать извне!
        InitializePanel();
    }

    public void InitializePanel()
    {
        // Вывод финального счета
        if (ScoreText != null)
        {
            ScoreText.text = ScoreManager.scoreAmount.ToString();
        }

        // Проверка массива звезд
        if (star == null || star.Length < 4)
        {
            Debug.LogError($"[LevelCompletePanel] На объекте {gameObject.name} не настроен массив звезд в инспекторе!");
            return;
        }

        // ШАГ 1: Базовый сброс всех звезд в полупрозрачный белый цвет
        for (int i = 0; i < star.Length; i++)
        {
            if (star[i] != null)
            {
                star[i].color = new Color(0f, 0f, 0f, 0.5f);
            }
        }

        int currentStars = 0;

        // ШАГ 2: Каскадная проверка заработанных звезд с защитой от NullReference
        if (ScoreManager.scoreAmount >= ScoreManager.TargetStarPlatinum)
        {
            currentStars = 4;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
        }
        else if (ScoreManager.scoreAmount >= ScoreManager.TargetStarGold)
        {
            currentStars = 3;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
        }
        else if (ScoreManager.scoreAmount >= ScoreManager.TargetStarSilver)
        {
            currentStars = 2;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
        }
        else if (ScoreManager.scoreAmount >= ScoreManager.TargetStarBronze)
        {
            currentStars = 1;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
        }

        // ШАГ 3: Запись рекорда в PlayerPrefs.
        int oldStars = PlayerPrefs.GetInt(StarsInLevel, 0);
        if (currentStars > oldStars)
        {
            PlayerPrefs.SetInt(StarsInLevel, currentStars);
            PlayerPrefs.Save();
        }
    }

    public void Sound()
    {
        if (ButtonSound != null && ButtonClip != null)
        {
            ButtonSound.clip = ButtonClip;
            ButtonSound.Play();
        }
    }

    public void MainMenuPressed()
    {
        SceneManager.LoadScene("Main Menu");
    }

    public void LevelMenuPressed()
    {
        SceneManager.LoadScene("Level Menu");
    }

    public void NextLevelPressed()
    {
        SceneManager.LoadScene(SceneName);
    }
}
