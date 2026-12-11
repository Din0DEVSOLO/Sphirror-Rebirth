using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public enum StarType
    {
        None = -1,
        Bronze = 0,
        Silver = 1,
        Gold = 2,
        Platinum = 3
    }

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

    [SerializeField] private Image[] star; // 0-Бронза, 1-Серебро, 2-Золото, 3-Платина

    [Header("Audio Settings")]
    private AudioSource audioSource;

    [Tooltip("Звуки для каждой звезды: Element 0-Бронза, 1-Серебро, 2-Золото, 3-Платина")]
    [SerializeField] private AudioClip[] starUnlockClips = new AudioClip[4];

    [SerializeField] private AudioClip AudioEventClip;

    [Tooltip("На какой звезде будет играть особый звук события (None — отключить)")]
    [SerializeField] private StarType AudioEventStar = StarType.Platinum;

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

    // Флаги, чтобы звук каждой звезды играл только один раз
    private bool[] starAudioPlayed = new bool[4];

    private void Awake()
    {
        Instance = this;

        TargetStarBronze = StarBronzeCounter;
        TargetStarSilver = StarSilverCounter;
        TargetStarGold = StarGoldCounter;
        TargetStarPlatinum = StarPlatinumCounter;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Start()
    {
        _scoreAmount = 0;

        for (int i = 0; i < starAudioPlayed.Length; i++)
        {
            starAudioPlayed[i] = false;
        }

        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (Score != null)
        {
            Score.text = _scoreAmount.ToString();
        }

        if (star == null || star.Length < 4)
            return;

        // Гасим все звезды
        for (int i = 0; i < star.Length; i++)
        {
            if (star[i] != null)
            {
                star[i].color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
            }
        }

        int currentMaxUnlockedStar = -1;

        if (_scoreAmount >= TargetStarPlatinum)
        {
            currentMaxUnlockedStar = 3;

            if (star[0] != null)
                star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);

            if (star[1] != null)
                star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);

            if (star[2] != null)
                star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);

            if (star[3] != null)
                star[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarGold)
        {
            currentMaxUnlockedStar = 2;

            if (star[0] != null)
                star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);

            if (star[1] != null)
                star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);

            if (star[2] != null)
                star[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarSilver)
        {
            currentMaxUnlockedStar = 1;

            if (star[0] != null)
                star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);

            if (star[1] != null)
                star[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
        }
        else if (_scoreAmount >= TargetStarBronze)
        {
            currentMaxUnlockedStar = 0;

            if (star[0] != null)
                star[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
        }

        if (currentMaxUnlockedStar >= 0)
        {
            CheckAndPlayStarSound(currentMaxUnlockedStar);
        }
    }

    private void CheckAndPlayStarSound(int maxStarIndex)
    {
        if (audioSource == null)
            return;

        for (int i = 0; i <= maxStarIndex; i++)
        {
            if (!starAudioPlayed[i])
            {
                starAudioPlayed[i] = true;

                // Если достигнута звезда, выбранная для события
                if (i == (int)AudioEventStar)
                {
                    if (AudioEventClip != null)
                    {
                        audioSource.PlayOneShot(AudioEventClip);
                    }
                }
                else
                {
                    // Играем индивидуальный звук для звезды i
                    if (starUnlockClips != null && i < starUnlockClips.Length && starUnlockClips[i] != null)
                    {
                        audioSource.PlayOneShot(starUnlockClips[i]);
                    }
                }
            }
        }
    }
}
