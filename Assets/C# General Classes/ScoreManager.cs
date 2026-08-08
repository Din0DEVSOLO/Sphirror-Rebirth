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

    void Awake()
    {
        Instance = this;

        // ИСПРАВЛЕНО: Переносим инициализацию таргетов в Awake, чтобы они гарантированно 
        // были доступны другим скриптам, даже если те запустятся раньше метода Start.
        TargetStarBronze = StarBronzeCounter;
        TargetStarSilver = StarSilverCounter;
        TargetStarGold = StarGoldCounter;
        TargetStarPlatinum = StarPlatinumCounter;
    }

    void Start()
    {
        // ИСПРАВЛЕНО: Сначала принудительно сбрасываем UI до базового состояния,
        // чтобы на старте сцены звезды сразу приняли нужный неактивный цвет.
        UpdateScoreUI();

        // Сбрасываем очки в 0
        scoreAmount = 0;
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
                // Ваш настроенный цвет для неактивных звезд
                star[i].color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
            }
        }

        // Шаг 2: Включаем цвета каскадом
        if (_scoreAmount >= TargetStarPlatinum)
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
}
