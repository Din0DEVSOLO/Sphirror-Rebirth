using UnityEngine;
using UnityEngine.UI;

public class EventForBackground : MonoBehaviour
{
    [SerializeField] private Image Background;
    [SerializeField] private GameObject CartoonButton;

    [Header("PlayerPrefs Keys")]
    public string Stage1Complete;
    public string Stage2Complete;
    public string Stage3Complete;
    public string Stage4Complete;
    public string Stage5Complete;
    public string TheGameComplete;

    private void Start()
    {
        ApplyStageColor();
    }

    private void ApplyStageColor()
    {
        // ѕровер€ем от финального к первому Ч приоритет у более поздних этапов
        if (IsStageComplete(TheGameComplete))
        {
            SetBackground(new Color(0.8541115f, 0.5654593f, 0.9150943f));
            CartoonButton?.SetActive(true);
        }
        else if (IsStageComplete(Stage5Complete))
        {
            SetBackground(new Color(0.8117647f, 0.6901961f, 0.3568628f));
        }
        else if (IsStageComplete(Stage4Complete))
        {
            SetBackground(new Color(0.6156863f, 0.4313726f, 0.6705883f));
        }
        else if (IsStageComplete(Stage3Complete))
        {
            SetBackground(new Color(0.7058824f, 0.3960784f, 0.3490196f));
        }
        else if (IsStageComplete(Stage2Complete))
        {
            SetBackground(new Color(0.3529412f, 0.7098039f, 0.4078431f));
        }
        else if (IsStageComplete(Stage1Complete))
        {
            SetBackground(new Color(0.4941176f, 0.4588235f, 1f));
        }
        else
        {
            // ÷вет по умолчанию
            SetBackground(new Color(0.1372549f, 0.5947402f, 0.7450981f));
        }
    }

    private bool IsStageComplete(string key)
    {
        return PlayerPrefs.GetInt(key, 0) == 1;
    }

    private void SetBackground(Color color)
    {
        Background.color = new Color(color.r, color.g, color.b, Background.color.a);
    }
}