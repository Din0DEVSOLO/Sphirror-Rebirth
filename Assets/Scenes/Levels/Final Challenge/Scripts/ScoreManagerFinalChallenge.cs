using UnityEngine;
using UnityEngine.UI;
using TMP_Text = TMPro.TMP_Text;
using System;

public class ScoreManagerFinalChallenge : MonoBehaviour
{
    public static int scoreAmount;
    public TMP_Text Score;

    [SerializeField] Image[] star;

    [SerializeField] int StarOceanCounter;
    [SerializeField] int StarPinkCounter;
    [SerializeField] int StarRedCounter;
    [SerializeField] int StarGreenCounter;
    [SerializeField] int StarPlatinumCounter;
    [SerializeField] int StarGoldCounter;
    [SerializeField] int StarSilverCounter;
    [SerializeField] int StarBronzeCounter;
    [SerializeField] GameObject[] Groups;
    [SerializeField] GameObject BonusGroup;
    [SerializeField] GameObject LevelMusic;
    [SerializeField] GameObject Timer;
    [SerializeField] Button PauseButton;

    public static int TargetStarOcean;
    public static int TargetStarPink;
    public static int TargetStarRed;
    public static int TargetStarGreen;
    public static int TargetStarPlatinum;
    public static int TargetStarGold;
    public static int TargetStarSilver;
    public static int TargetStarBronze;
    public static int scoreTarget0;

    // Флаг для предотвращения повторного вызова ачивки каждый кадр
    private bool isWorldRecordUnlocked = false;

    void Start()
    {
        scoreAmount = 0;

        TargetStarOcean = StarOceanCounter;
        TargetStarPink = StarPinkCounter;
        TargetStarRed = StarRedCounter;
        TargetStarGreen = StarGreenCounter;
        TargetStarPlatinum = StarPlatinumCounter;
        TargetStarGold = StarGoldCounter;
        TargetStarSilver = StarSilverCounter;
        TargetStarBronze = StarBronzeCounter;
    }

    void Update()
    {
        if (Score != null)
        {
            Score.text = "" + scoreAmount;
        }

        // ПРОВЕРКА НА МИРОВОЙ РЕКОРД (2000 очков)
        if (scoreAmount >= 2000 && !isWorldRecordUnlocked)
        {
            isWorldRecordUnlocked = true;

            Debug.Log("[ScoreManagerFinalChallenge] Игрок набрал 2000 очков! Отправляем запрос на ачивку: IconWorldRecord");

            if (AchievementsManager.Instance != null)
            {
                AchievementsManager.Instance.Unlock(AchievementsManager.GameAchievement.IconWorldRecord);
            }
            else
            {
                Debug.LogError("[ScoreManagerFinalChallenge] Ошибка! AchievementsManager не найден. Убедитесь, что объект с ним создан при старте игры.");
            }
        }

        if (scoreAmount >= TargetStarBronze)
        {
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
        }

        if (scoreAmount >= TargetStarSilver && scoreAmount != TargetStarGold && scoreAmount != TargetStarPlatinum && scoreAmount != TargetStarGreen && scoreAmount != TargetStarRed && scoreAmount != TargetStarPink && scoreAmount != TargetStarOcean)
        {
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
        }

        if (scoreAmount >= TargetStarGold && scoreAmount != TargetStarPlatinum && scoreAmount != TargetStarGreen && scoreAmount != TargetStarRed && scoreAmount != TargetStarPink && scoreAmount != TargetStarOcean)
        {
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
            star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
        }

        if (scoreAmount >= TargetStarPlatinum && scoreAmount != TargetStarGreen && scoreAmount != TargetStarRed && scoreAmount != TargetStarPink && scoreAmount != TargetStarOcean)
        {
            star[3].color = new Color(star[3].color.r, star[3].color.g, star[3].color.b, 255);
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
            star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
        }

        if (scoreAmount >= TargetStarGreen && scoreAmount != TargetStarRed && scoreAmount != TargetStarPink && scoreAmount != TargetStarOcean)
        {
            star[3].color = new Color(star[3].color.r, star[3].color.g, star[3].color.b, 255);
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
            star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
            star[4].color = new Color(star[4].color.r, star[4].color.g, star[4].color.b, 255);
        }

        if (scoreAmount >= TargetStarRed && scoreAmount != TargetStarPink && scoreAmount != TargetStarOcean)
        {
            star[3].color = new Color(star[3].color.r, star[3].color.g, star[3].color.b, 255);
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
            star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
            star[4].color = new Color(star[4].color.r, star[4].color.g, star[4].color.b, 255);
            star[5].color = new Color(star[5].color.r, star[5].color.g, star[5].color.b, 255);
        }

        if (scoreAmount >= TargetStarPink && scoreAmount != TargetStarOcean)
        {
            star[3].color = new Color(star[3].color.r, star[3].color.g, star[3].color.b, 255);
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
            star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
            star[4].color = new Color(star[4].color.r, star[4].color.g, star[4].color.b, 255);
            star[5].color = new Color(star[5].color.r, star[5].color.g, star[5].color.b, 255);
            star[6].color = new Color(star[6].color.r, star[6].color.g, star[6].color.b, 255);

            for (int i = 0; i < Groups.Length; i++)
            {
                Groups[i].SetActive(false);
            }

            BonusGroup.SetActive(true);
            Destroy(LevelMusic);
            Destroy(Timer);
            PauseButton.interactable = false;
        }

        if (scoreAmount >= TargetStarOcean)
        {
            star[3].color = new Color(star[3].color.r, star[3].color.g, star[3].color.b, 255);
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
            star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
            star[4].color = new Color(star[4].color.r, star[4].color.g, star[4].color.b, 255);
            star[5].color = new Color(star[5].color.r, star[5].color.g, star[5].color.b, 255);
            star[6].color = new Color(star[6].color.r, star[6].color.g, star[6].color.b, 255);
            star[7].color = new Color(star[7].color.r, star[7].color.g, star[7].color.b, 255);
        }
    }
}
