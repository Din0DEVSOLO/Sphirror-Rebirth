using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinalChallengeCompletePanel : MonoBehaviour
{
    private AudioSource ButtonSound;

    [SerializeField] private AudioClip ButtonClip;
    [SerializeField] private TMP_Text ScoreText;

    [Header("Звезды (Перетащить ровно 8 объектов от 1 до 8)")]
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

        // Запуск инициализации панели
        InitializePanel();
    }

    public void InitializePanel()
    {
        // Вывод финального счета испытания
        if (ScoreText != null)
        {
            ScoreText.text = ScoreManagerFinalChallenge.scoreAmount.ToString();
        }

        // Проверка массива звезд на дурака
        if (star == null || star.Length < 8)
        {
            Debug.LogError($"[FinalChallengeCompletePanel] На объекте {gameObject.name} не настроен массив из 8 звезд в инспекторе!");
            return;
        }

        // ШАГ 1: Базовый сброс всех 8 звезд в полупрозрачный белый цвет
        for (int i = 0; i < star.Length; i++)
        {
            if (star[i] != null)
            {
                star[i].color = new Color(0f, 0f, 0f, 0.5f);
            }
        }

        int currentStars = 0;

        // ШАГ 2: Каскадная проверка заработанных звезд с правильными цветами и альфой 1.0f
        if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarOcean)
        {
            currentStars = 8;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f); // 1: Бронза
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f); // 2: Серебро
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f); // 3: Золото
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f); // 4: Платина
            if (star[4] != null) star[4].color = new Color(0.1f, 1.0f, 0.0f, 1.0f); // 5: Зеленая
            if (star[5] != null) star[5].color = new Color(1.0f, 0.0f, 0.0f, 1.0f); // 6: Красная
            if (star[6] != null) star[6].color = new Color(1.0f, 0.0f, 0.8f, 1.0f); // 7: Розовая
            if (star[7] != null) star[7].color = new Color(0.0f, 0.9f, 0.0f, 1.0f); // 8: Океан
        }
        else if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarPink)
        {
            currentStars = 7;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (star[4] != null) star[4].color = new Color(0.1f, 1.0f, 0.0f, 1.0f);
            if (star[5] != null) star[5].color = new Color(1.0f, 0.0f, 0.0f, 1.0f);
            if (star[6] != null) star[6].color = new Color(1.0f, 0.0f, 0.8f, 1.0f);
        }
        else if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarRed)
        {
            currentStars = 6;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (star[4] != null) star[4].color = new Color(0.1f, 1.0f, 0.0f, 1.0f);
            if (star[5] != null) star[5].color = new Color(1.0f, 0.0f, 0.0f, 1.0f);
        }
        else if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarGreen)
        {
            currentStars = 5;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (star[4] != null) star[4].color = new Color(0.1f, 1.0f, 0.0f, 1.0f);
        }
        else if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarPlatinum)
        {
            currentStars = 4;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
        }
        else if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarGold)
        {
            currentStars = 3;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
        }
        else if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarSilver)
        {
            currentStars = 2;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
        }
        else if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarBronze)
        {
            currentStars = 1;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
        }

        // ШАГ 3: Запись нового рекорда в PlayerPrefs.
        // Сохраняется только в том случае, если текущее количество звезд БОЛЬШЕ, чем старый рекорд.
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

    public void PageSpecialLevelPressed()
    {
        SceneManager.LoadScene("Page Special level");
    }

    public void RestartFinalChallengePressed()
    {
        SceneManager.LoadScene("Final Challenge");
    }

    public void CartoonPressed()
    {
        SceneManager.LoadScene("Cartoon");
    }
}

