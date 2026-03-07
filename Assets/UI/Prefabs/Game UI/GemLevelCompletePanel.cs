using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GemLevelCompletePanel : MonoBehaviour
{
    private AudioSource ButtonSound;

    [SerializeField] AudioClip ButtonClip;
    [SerializeField] private string SceneName;
    [SerializeField] TMP_Text ScoreText;
    [SerializeField] Image Gem;

    public string GemEvent;

    private void Start()
    {
        ButtonSound = GetComponent<AudioSource>();

        if (ButtonSound == null)
        {
            ButtonSound = gameObject.AddComponent<AudioSource>();
        }

        if (ScoreText != null)
        {
            ScoreText.text = "" + GemScoreManager.scoreAmount;
        }



        if (GemScoreManager.scoreAmount >= GemScoreManager.TargetGem)
        {
            Gem.color = new Color(Gem.color.r, Gem.color.g, Gem.color.b, 255);

                PlayerPrefs.SetInt(GemEvent, 1);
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

    public void BonusLevelsScenePressed()
    {
        SceneManager.LoadScene("Bonus Levels");
    }

    public void NextLevelPressed()
    {
        SceneManager.LoadScene(SceneName);
    }

}

