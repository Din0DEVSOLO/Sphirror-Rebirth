using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static int scoreAmount;
    public TMP_Text Score;

    [SerializeField] Image[] star;
    [SerializeField] int StarPlatinumCounter;
    [SerializeField] int StarGoldCounter;
    [SerializeField] int StarSilverCounter;
    [SerializeField] int StarBronzeCounter;

    public static int TargetStarPlatinum;
    public static int TargetStarGold;
    public static int TargetStarSilver;
    public static int TargetStarBronze;
    public static int scoreTarget0;
  
    void Start()
    {
        scoreAmount = 0;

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

            if (scoreAmount >= TargetStarBronze)
            {
                star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            }

            if (scoreAmount >= TargetStarSilver && scoreAmount != TargetStarGold && scoreAmount != TargetStarPlatinum)
            {
                star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
                star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);

            }

            if (scoreAmount >= TargetStarGold && scoreAmount != TargetStarPlatinum)
            {
                star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
                star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
                star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
            }

            if (scoreAmount >= TargetStarPlatinum)
            {
                star[3].color = new Color(star[3].color.r, star[3].color.g, star[3].color.b, 255);
                star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
                star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
                star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
            }
    }
}
