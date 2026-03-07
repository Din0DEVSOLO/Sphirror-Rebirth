using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class LevelCompletePanel : MonoBehaviour
{
    private AudioSource ButtonSound;

    [SerializeField] AudioClip ButtonClip;
    [SerializeField] private string SceneName;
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
            ScoreText.text = "" + ScoreManager.scoreAmount;
        }


            if (ScoreManager.scoreAmount >= ScoreManager.TargetStarBronze)
            {
                star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);

                if (PlayerPrefs.GetInt(StarsInLevel) != 2 && PlayerPrefs.GetInt(StarsInLevel) != 3 && PlayerPrefs.GetInt(StarsInLevel) != 4)
                {
                    PlayerPrefs.SetInt(StarsInLevel, 1);
                    PlayerPrefs.Save();
                }
            }

            if (ScoreManager.scoreAmount >= ScoreManager.TargetStarSilver)
            {
                star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
                star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);

                if (PlayerPrefs.GetInt(StarsInLevel) != 3 && PlayerPrefs.GetInt(StarsInLevel) != 4)
                {
                    PlayerPrefs.SetInt(StarsInLevel, 2);
                    PlayerPrefs.Save();
                }
            }

            if (ScoreManager.scoreAmount >= ScoreManager.TargetStarGold)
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

            if (ScoreManager.scoreAmount >= ScoreManager.TargetStarPlatinum)
            {
                star[3].color = new Color(star[3].color.r, star[3].color.g, star[3].color.b, 255);
                star[0].color = new Color(star[0].color.r, star[0].color.g, star[0].color.b, 255);
                star[1].color = new Color(star[1].color.r, star[1].color.g, star[1].color.b, 255);
                star[2].color = new Color(star[2].color.r, star[2].color.g, star[2].color.b, 255);
                PlayerPrefs.SetInt(StarsInLevel, 4);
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

    public void StagePressed()
    {
        SceneManager.LoadScene("Stages");
    }

    public void NextLevelPressed()
    {
        SceneManager.LoadScene(SceneName);
    }

}
