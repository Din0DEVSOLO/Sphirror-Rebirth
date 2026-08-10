using UnityEngine;
using UnityEngine.UI;
using TMP_Text = TMPro.TMP_Text;

public class ScoreManagerFinalChallenge : MonoBehaviour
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

    public static ScoreManagerFinalChallenge Instance { get; private set; }

    [Header("UI Elements")]
    public TMP_Text Score;
    [SerializeField] private Image[] star; // Массив из 8 звезд: 0-Бронза, 1-Серебро, 2-Золото, 3-Платина, 4-Зеленая, 5-Красная, 6-Розовая, 7-Океан

    [Header("Audio Settings")]
    private AudioSource audioSource; // Ссылка на AudioSource (найдется сам, если на этом же объекте)
    [SerializeField] private AudioClip starUnlockClip; // Аудиоклип для зажигания звезды

    [Header("Настройки очков для инспектора")]
    [SerializeField] private int StarBronzeCounter;
    [SerializeField] private int StarSilverCounter;
    [SerializeField] private int StarGoldCounter;
    [SerializeField] private int StarPlatinumCounter;
    [SerializeField] private int StarGreenCounter;
    [SerializeField] private int StarRedCounter;
    [SerializeField] private int StarPinkCounter;
    [SerializeField] private int StarOceanCounter;

    [Header("Игровые объекты уровня")]
    [SerializeField] private GameObject[] Groups;
    [SerializeField] private GameObject BonusGroup;
    [SerializeField] private GameObject LevelMusic;
    [SerializeField] private GameObject Timer;
    [SerializeField] private Button PauseButton;

    public static int TargetStarBronze;
    public static int TargetStarSilver;
    public static int TargetStarGold;
    public static int TargetStarPlatinum;
    public static int TargetStarGreen;
    public static int TargetStarRed;
    public static int TargetStarPink;
    public static int TargetStarOcean;
    public static int scoreTarget0;

    private bool isWorldRecordUnlocked = false;
    private bool isPinkBonusActivated = false;

    // Массив флагов для отслеживания звуков 8 звезд (от 0 до 7)
    private bool[] starAudioPlayed = new bool[8];

    void Awake()
    {
        Instance = this;

        TargetStarBronze = StarBronzeCounter;
        TargetStarSilver = StarSilverCounter;
        TargetStarGold = StarGoldCounter;
        TargetStarPlatinum = StarPlatinumCounter;
        TargetStarGreen = StarGreenCounter;
        TargetStarRed = StarRedCounter;
        TargetStarPink = StarPinkCounter;
        TargetStarOcean = StarOceanCounter;

        // Автоматический поиск AudioSource на объекте
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    void Start()
    {
        // ИСПРАВЛЕНО: Сначала полностью чистим статические данные из памяти
        _scoreAmount = 0;
        isWorldRecordUnlocked = false;
        isPinkBonusActivated = false;

        // ИСПРАВЛЕНО: Принудительно сбрасываем флаги аудио, чтобы они не оставались true после рестарта
        for (int i = 0; i < starAudioPlayed.Length; i++)
        {
            starAudioPlayed[i] = false;
        }

        // ТЕПЕРЬ обновляем интерфейс и гасим старые звезды
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (Score != null)
        {
            Score.text = _scoreAmount.ToString();
        }

        // Проверка на мировой рекорд (2000 очков)
        if (_scoreAmount >= 2000 && !isWorldRecordUnlocked)
        {
            isWorldRecordUnlocked = true;
            Debug.Log("[ScoreManagerFinalChallenge] Игрок набрал 2000 очков! Отправляем запрос на ачивку: IconWorldRecord");

            if (AchievementsManager.Instance != null)
            {
                AchievementsManager.Instance.Unlock(AchievementsManager.GameAchievement.IconWorldRecord);
            }
            else
            {
                Debug.LogError("[ScoreManagerFinalChallenge] Ошибка! AchievementsManager не найден.");
            }
        }

        if (star == null || star.Length < 8) return;

        // ШАГ 1: Сброс всех звезд в дефолтный темный/полупрозрачный цвет
        for (int i = 0; i < star.Length; i++)
        {
            if (star[i] != null)
            {
                star[i].color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
            }
        }

        int currentMaxUnlockedStar = -1;

        // ШАГ 2: Каскадная проверка заработанных звезд (от Океана к Бронзе)
        if (_scoreAmount >= TargetStarOcean)
        {
            currentMaxUnlockedStar = 7;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (star[4] != null) star[4].color = new Color(0.1f, 1.0f, 0.0f, 1.0f);
            if (star[5] != null) star[5].color = new Color(1.0f, 0.0f, 0.0f, 1.0f);
            if (star[6] != null) star[6].color = new Color(1.0f, 0.0f, 0.8f, 1.0f);
            if (star[7] != null) star[7].color = new Color(0.0f, 0.85f, 1.0f, 1.0f); // ИСПРАВЛЕНО на океанический бирюзовый

            ActivateBonusStage();
        }
        else if (_scoreAmount >= TargetStarPink)
        {
            currentMaxUnlockedStar = 6;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (star[4] != null) star[4].color = new Color(0.1f, 1.0f, 0.0f, 1.0f);
            if (star[5] != null) star[5].color = new Color(1.0f, 0.0f, 0.0f, 1.0f);
            if (star[6] != null) star[6].color = new Color(1.0f, 0.0f, 0.8f, 1.0f);

            ActivateBonusStage();
        }
        else if (_scoreAmount >= TargetStarRed)
        {
            currentMaxUnlockedStar = 5;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (star[4] != null) star[4].color = new Color(0.1f, 1.0f, 0.0f, 1.0f);
            if (star[5] != null) star[5].color = new Color(1.0f, 0.0f, 0.0f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarGreen)
        {
            currentMaxUnlockedStar = 4;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (star[4] != null) star[4].color = new Color(0.1f, 1.0f, 0.0f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarPlatinum)
        {
            currentMaxUnlockedStar = 3;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarGold)
        {
            currentMaxUnlockedStar = 2;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarSilver)
        {
            currentMaxUnlockedStar = 1;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarBronze)
        {
            currentMaxUnlockedStar = 0;
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
        }

        // ШАГ 3: Проверка и запуск звука
        if (currentMaxUnlockedStar >= 0)
        {
            CheckAndPlayStarSound(currentMaxUnlockedStar);
        }
    }

    private void CheckAndPlayStarSound(int maxStarIndex)
    {
        bool playedAnySound = false;

        for (int i = 0; i <= maxStarIndex; i++)
        {
            if (!starAudioPlayed[i])
            {
                starAudioPlayed[i] = true;
                playedAnySound = true;
            }
        }

        if (playedAnySound && audioSource != null && starUnlockClip != null)
        {
            audioSource.PlayOneShot(starUnlockClip);
        }
    }

    private void ActivateBonusStage()
    {
        if (isPinkBonusActivated) return;
        isPinkBonusActivated = true;

        if (Groups != null)
        {
            for (int i = 0; i < Groups.Length; i++)
            {
                if (Groups[i] != null)
                {
                    Groups[i].SetActive(false);
                }
            }
        }

        if (BonusGroup != null) BonusGroup.SetActive(true);
        if (LevelMusic != null) Destroy(LevelMusic);
        if (Timer != null) Destroy(Timer);
        if (PauseButton != null) PauseButton.interactable = false;
    }
}
