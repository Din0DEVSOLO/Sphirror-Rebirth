using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    private static int _scoreAmount;
    public static int scoreAmount
    {
        get => _scoreAmount;
        set
        {
            _scoreAmount = value;
            if (Instance != null)
            {
                Instance.UpdateScoreUI();
            }
        }
    }

    public static ScoreManager Instance { get; private set; }

    [Header("UI Elements")]
    public TMP_Text Score;
    [SerializeField] private Image[] star; // 0 - Бронза, 1 - Серебро, 2 - Золото, 3 - Платина

    [Header("Audio Settings")]
    private AudioSource audioSource; // Ссылка на ваш AudioSource
    [SerializeField] private AudioClip starUnlockClip; // Аудиоклип для зажигания звезды

    [Header("Настройки очков для инспектора")]
    [SerializeField] private int StarBronzeCounter;
    [SerializeField] private int StarSilverCounter;
    [SerializeField] private int StarGoldCounter;
    [SerializeField] private int StarPlatinumCounter;

    public static int TargetStarBronze;
    public static int TargetStarSilver;
    public static int TargetStarGold;
    public static int TargetStarPlatinum;
    public static int scoreTarget0;

    // Массив флагов для отслеживания, какие звезды уже проиграли звук
    private bool[] starAudioPlayed = new bool[4];

    void Awake()
    {
        Instance = this;

        TargetStarBronze = StarBronzeCounter;
        TargetStarSilver = StarSilverCounter;
        TargetStarGold = StarGoldCounter;
        TargetStarPlatinum = StarPlatinumCounter;

        // Автоматически ищем AudioSource на этом же объекте, если забыли перетащить в инспекторе
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    void Start()
    {
        // СНАЧАЛА обнуляем статическое поле в обход свойства, чтобы не вызывать UI раньше времени
        _scoreAmount = 0;

        // Сбрасываем флаги аудио, чтобы они точно были чистыми при перезапуске сцены
        for (int i = 0; i < starAudioPlayed.Length; i++)
        {
            starAudioPlayed[i] = false;
        }

        // ТЕПЕРЬ принудительно обновляем UI (он обнулится и погасит звезды)
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (Score != null)
        {
            Score.text = _scoreAmount.ToString();
        }

        if (star == null || star.Length < 4) return;

        // Шаг 1: Сбрасываем все звезды в дефолтный темный/полупрозрачный цвет
        for (int i = 0; i < star.Length; i++)
        {
            if (star[i] != null)
            {
                star[i].color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
            }
        }

        // Переменная для фиксации, какую максимальную звезду мы открыли в данный момент
        int currentMaxUnlockedStar = -1;

        // Шаг 2: Каскадная проверка очков
        if (_scoreAmount >= TargetStarPlatinum)
        {
            currentMaxUnlockedStar = 3; // Индекс платины
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarGold)
        {
            currentMaxUnlockedStar = 2; // Индекс золота
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarSilver)
        {
            currentMaxUnlockedStar = 1; // Индекс серебра
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarBronze)
        {
            currentMaxUnlockedStar = 0; // Индекс бронзы
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
        }

        // Шаг 3: Проверяем и запускаем аудио по цепочке для всех открытых звезд
        if (currentMaxUnlockedStar >= 0)
        {
            CheckAndPlayStarSound(currentMaxUnlockedStar);
        }
    }

    // Метод проверяет, играл ли звук для этой и всех предыдущих звезд
    private void CheckAndPlayStarSound(int maxStarIndex)
    {
        bool playedAnySound = false;

        // Идем от 0 до текущей максимальной звезды. Если игрок получил ОЧЕНЬ много очков сразу, 
        // звук отыграет для каждой новой открытой звезды.
        for (int i = 0; i <= maxStarIndex; i++)
        {
            if (!starAudioPlayed[i])
            {
                starAudioPlayed[i] = true;
                playedAnySound = true;
            }
        }

        // Если зажглась хотя бы одна новая звезда и аудио-компоненты настроены — воспроизводим звук
        if (playedAnySound && audioSource != null && starUnlockClip != null)
        {
            // Используем PlayOneShot, чтобы звуки могли накладываться, если они открылись одновременно
            audioSource.PlayOneShot(starUnlockClip);
        }
    }
}
