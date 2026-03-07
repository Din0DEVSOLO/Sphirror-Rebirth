using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class FinalChallengeCompletePanel : MonoBehaviour
{
    private AudioSource ButtonSound;

    [SerializeField] AudioClip ButtonClip;
    [SerializeField] TMP_Text ScoreText;
    [SerializeField] Image[] star;

    public string StarsInLevel;

    private void Start()
    {
        ButtonSound = GetComponent<AudioSource>();

        if (ButtonSound == null)
        {
            ButtonSound = gameObject.AddComponent<AudioSource>();
        }

        if (ScoreText != null)
        {
            ScoreText.text = "" + ScoreManagerFinalChallenge.scoreAmount;
        }


        if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarBronze)
        {
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);

            if (PlayerPrefs.GetInt(StarsInLevel) != 2 && PlayerPrefs.GetInt(StarsInLevel) != 3 && PlayerPrefs.GetInt(StarsInLevel) != 4)
            {
                PlayerPrefs.SetInt(StarsInLevel, 1);
                PlayerPrefs.Save();
            }
        }

        if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarSilver)
        {
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);

            if (PlayerPrefs.GetInt(StarsInLevel) != 3 && PlayerPrefs.GetInt(StarsInLevel) != 4)
            {
                PlayerPrefs.SetInt(StarsInLevel, 2);
                PlayerPrefs.Save();
            }
        }

        if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarGold)
        {
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
            star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);

            if (PlayerPrefs.GetInt(StarsInLevel) != 4)
            {
                PlayerPrefs.SetInt(StarsInLevel, 3);
                PlayerPrefs.Save();
            }

        }

        if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarPlatinum)
        {
            star[3].color = new Color(star[3].color.r, star[3].color.g, star[3].color.b, 255);
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
            star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
            PlayerPrefs.SetInt(StarsInLevel, 4);
            PlayerPrefs.Save();
        }

        if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarGreen)
        {
            star[3].color = new Color(star[3].color.r, star[3].color.g, star[3].color.b, 255);
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
            star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
            star[4].color = new Color(star[4].color.r, star[4].color.g, star[4].color.b, 255);
            PlayerPrefs.SetInt(StarsInLevel, 5);
            PlayerPrefs.Save();
        }

        if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarRed)
        {
            star[3].color = new Color(star[3].color.r, star[3].color.g, star[3].color.b, 255);
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
            star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
            star[4].color = new Color(star[4].color.r, star[4].color.g, star[4].color.b, 255);
            star[5].color = new Color(star[5].color.r, star[5].color.g, star[5].color.b, 255);
            PlayerPrefs.SetInt(StarsInLevel, 6);
            PlayerPrefs.Save();
        }

        if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarPink)
        {
            star[3].color = new Color(star[3].color.r, star[3].color.g, star[3].color.b, 255);
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
            star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
            star[4].color = new Color(star[4].color.r, star[4].color.g, star[4].color.b, 255);
            star[5].color = new Color(star[5].color.r, star[5].color.g, star[5].color.b, 255);
            star[6].color = new Color(star[6].color.r, star[6].color.g, star[6].color.b, 255);
            PlayerPrefs.SetInt(StarsInLevel, 7);
            PlayerPrefs.Save();
        }

        if (ScoreManagerFinalChallenge.scoreAmount >= ScoreManagerFinalChallenge.TargetStarOcean)
        {
            star[3].color = new Color(star[3].color.r, star[3].color.g, star[3].color.b, 255);
            star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
            star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
            star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
            star[4].color = new Color(star[4].color.r, star[4].color.g, star[4].color.b, 255);
            star[5].color = new Color(star[5].color.r, star[5].color.g, star[5].color.b, 255);
            star[6].color = new Color(star[6].color.r, star[6].color.g, star[6].color.b, 255);
            star[7].color = new Color(star[7].color.r, star[7].color.g, star[7].color.b, 255);
            PlayerPrefs.SetInt(StarsInLevel, 8);
            PlayerPrefs.Save();
        }
    }

    public void Sound()
    {
        ButtonSound.clip = ButtonClip;
        ButtonSound.Play();
    }

    public void MainMenuPressed()
    {
        SceneManager.LoadScene("Main Menu");
    }

    public void LastStagePressed()
    {
        SceneManager.LoadScene("Last Stage");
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

