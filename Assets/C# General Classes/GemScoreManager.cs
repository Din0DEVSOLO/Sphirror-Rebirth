using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GemScoreManager : MonoBehaviour
{
    public static int scoreAmount;
    public TMP_Text Score;

    [SerializeField] Image Gem;
    [SerializeField] GameObject GemModel;
    [SerializeField] int GemCounter;
    
    public static int TargetGem;
 

    void Start()
    {
        scoreAmount = 0;

        TargetGem = GemCounter;
      
    }

    void Update()
    {
        if (Score != null)
        {
            Score.text = "" + scoreAmount;
        }

            if (scoreAmount >= TargetGem)
            {
                Gem.color = new Color(Gem.color.r, Gem.color.g, Gem.color.b, 255);
                GemModel.SetActive(true);
            }   
    }
}

