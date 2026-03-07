using UnityEngine;
using UnityEngine.UI;

public class GemFoundForLastStage : MonoBehaviour
{
    [SerializeField] Image GemImage;
    [SerializeField] Color GemColor;
    public string Gem;

    void Start()
    {
        if (PlayerPrefs.GetInt(Gem) == 1)
        {
            GemImage.color = GemColor;
        }
    }
}





