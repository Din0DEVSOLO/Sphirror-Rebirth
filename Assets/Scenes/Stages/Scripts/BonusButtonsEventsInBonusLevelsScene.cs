using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BonusButtonsEventsInBonusLevelsScene : MonoBehaviour
{
    [SerializeField] Image GemImage;
    public string Gem;
    public Button btn;
    [SerializeField] private string SceneName;
    public string OpenBonusLevel;
    [SerializeField] Color GemColor;


    public void BonusLevelPressed()
    {
        SceneManager.LoadScene(SceneName);
    }


 
    void Start()
    {
         if (PlayerPrefs.GetInt(OpenBonusLevel) == 1)
        {
            btn.interactable = true;
        }

         if (PlayerPrefs.GetInt(Gem) == 1)
        {
            GemImage.color = GemColor;
            btn.interactable = true;
        }

    }

}