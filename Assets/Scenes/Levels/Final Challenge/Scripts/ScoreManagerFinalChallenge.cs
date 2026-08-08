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
    private bool isPinkBonusActivated = false; // Флаг против дублирования выключения логики в Pink-стадии

    void Awake()
    {
        Instance = this;

        // Переносим инициализацию таргетов в Awake для безопасного порядка выполнения
        TargetStarBronze = StarBronzeCounter;
        TargetStarSilver = StarSilverCounter;
        TargetStarGold = StarGoldCounter;
        TargetStarPlatinum = StarPlatinumCounter;
        TargetStarGreen = StarGreenCounter;
        TargetStarRed = StarRedCounter;
        TargetStarPink = StarPinkCounter;
        TargetStarOcean = StarOceanCounter;
    }

    void Start()
    {
        // Принудительно задаем базовый вид UI при старте
        UpdateScoreUI();

        // Сбрасываем очки (это триггерит свойство и обновит текст/базовый цвет)
        scoreAmount = 0;
    }

    private void UpdateScoreUI()
    {
        // Обновляем текст счета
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

        // ШАГ 2: Каскадная проверка заработанных звезд (от Океана к Бронзе)
        // Новые цвета: 4-я(Зеленая): 0.1, 1, 0 | 5-я(Красная): 1, 0, 0 | 6-я(Розовая): 1, 0, 0.8 | 7-я(Океан): 0, 0.9, 0
        if (_scoreAmount >= TargetStarOcean)
        {
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);   // Бронза
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f); // Серебро
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);  // Золото
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f); // Платина
            if (star[4] != null) star[4].color = new Color(0.1f, 1.0f, 0.0f, 1.0f);   // Зеленая (0.1, 1, 0)
            if (star[5] != null) star[5].color = new Color(1.0f, 0.0f, 0.0f, 1.0f);   // Красная (1, 0, 0)
            if (star[6] != null) star[6].color = new Color(1.0f, 0.0f, 0.8f, 1.0f);   // Розовая (1, 0, 0.8)
            if (star[7] != null) star[7].color = new Color(0.0f, 0.9f, 0.7f, 1.0f); // Больше зеленого, меньше синего
 
            ActivateBonusStage(); // Активируем логику бонусов, если перешагнули Розовую
        }
        else if (_scoreAmount >= TargetStarPink)
        {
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
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (star[4] != null) star[4].color = new Color(0.1f, 1.0f, 0.0f, 1.0f);
            if (star[5] != null) star[5].color = new Color(1.0f, 0.0f, 0.0f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarGreen)
        {
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (star[4] != null) star[4].color = new Color(0.1f, 1.0f, 0.0f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarPlatinum)
        {
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (star[3] != null) star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarGold)
        {
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (star[2] != null) star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarSilver)
        {
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (star[1] != null) star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarBronze)
        {
            if (star[0] != null) star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
        }
    }

    // Вынесенная логика активации бонусного раунда для чистоты кода
    private void ActivateBonusStage()
    {
        if (isPinkBonusActivated) return;
        isPinkBonusActivated = true;

        if (Groups != null)
        {
            for (int i = 0; i < Groups.Length; i++)
            {
                if (Groups[i] != null) Groups[i].SetActive(false);
            }
        }

        if (BonusGroup != null) BonusGroup.SetActive(true);
        if (LevelMusic != null) Destroy(LevelMusic);
        if (Timer != null) Destroy(Timer);
        if (PauseButton != null) PauseButton.interactable = false;
    }
}
