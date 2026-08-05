using UnityEngine;
using UnityEngine.UI;

public class GemFoundForLastStage : MonoBehaviour
{
    [SerializeField] Image GemImage;
    [SerializeField] Color GemColor;
    [SerializeField] GameObject GemModelMenu;
    public string Gem;

    void Start()
    {
        if (PlayerPrefs.GetInt(Gem) == 1)
        {
            GemImage.color = GemColor;   
            GemModelMenu.SetActive(true);
        }
    }
}





