using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GemScoreManager : MonoBehaviour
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
                Instance.UpdateGemUI();
            }
        }
    }

    public static GemScoreManager Instance { get; private set; }

    [Header("UI Elements")]
    public TMP_Text Score;
    [SerializeField] private Image Gem;
    [SerializeField] private GameObject GemModel;

    [Header("Настройки самоцветов")]
    [SerializeField] private int GemCounter;

    public static int TargetGem;
    private bool isGemUnlocked = false; // Флаг, чтобы не включать модель каждый кадр

    void Awake()
    {
        Instance = this;
        TargetGem = GemCounter;
    }

    void Start()
    {
        // Базовый сброс UI на старте (делаем иконку тусклой)
        if (Gem != null)
        {
            Gem.color = new Color(Gem.color.r, Gem.color.g, Gem.color.b, 0.1f);
        }

        if (GemModel != null)
        {
            GemModel.SetActive(false);
        }

        // Сбрасываем счет в 0
        scoreAmount = 0;
    }

    private void UpdateGemUI()
    {
        // Обновляем текст счета самоцветов
        if (Score != null)
        {
            Score.text = _scoreAmount.ToString();
        }

        // Проверяем достижение цели
        if (_scoreAmount >= TargetGem && !isGemUnlocked)
        {
            isGemUnlocked = true;

            // Зажигаем иконку самоцвета на UI (альфа 1.0f)
            if (Gem != null)
            {
                Gem.color = new Color(Gem.color.r, Gem.color.g, Gem.color.b, 1.0f);
            }

            // Активируем 3D/UI модель самоцвета
            if (GemModel != null)
            {
                GemModel.SetActive(true);
            }
        }
    }
}
