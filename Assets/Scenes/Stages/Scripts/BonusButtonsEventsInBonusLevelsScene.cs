using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BonusButtonsEventsInBonusLevelsScene : MonoBehaviour
{
    [SerializeField] Image GemImage;
    public string Gem;
    public Button btn;
    [SerializeField] private string SceneName;
    [SerializeField] GameObject LoadingScreen;
    public string OpenBonusLevel;
    [SerializeField] Color GemColor;
    [SerializeField] GameObject GemMenuModel;


    public void BonusLevelPressed()
    {
        SceneManager.LoadScene(SceneName);
        LoadingScreen.SetActive(true);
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
            GemMenuModel.SetActive(true);
            btn.interactable = true;
        }

    }

}