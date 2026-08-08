using UnityEngine;
using UnityEngine.UI;

public class EventForBackground : MonoBehaviour
{
    [SerializeField] private Image Background;
    [SerializeField] private GameObject CartoonButton;
    [SerializeField] private Button CreditsButton;
    [SerializeField] private Image IconCreditsButton; // Ваша иконка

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
        // Проверяем от финального к первому — приоритет у более поздних этапов
        if (IsStageComplete(TheGameComplete))
        {
            SetBackground(new Color(0.8541115f, 0.5654593f, 0.9150943f));
            CartoonButton?.SetActive(true);
            CreditsButton.interactable = true;

            // Включаем альфу иконки на максимум (1.0) в тот же момент
            SetIconAlpha(1f);
        }
        else if (IsStageComplete(Stage5Complete))
        {
            SetBackground(new Color(0.8117647f, 0.6901961f, 0.3568628f));
            SetIconAlpha(0.3f); // Ограничиваем видимость, пока финал не пройден
        }
        else if (IsStageComplete(Stage4Complete))
        {
            SetBackground(new Color(0.6156863f, 0.4313726f, 0.6705883f));
            SetIconAlpha(0.3f);
        }
        else if (IsStageComplete(Stage3Complete))
        {
            SetBackground(new Color(0.7058824f, 0.3960784f, 0.3490196f));
            SetIconAlpha(0.3f);
        }
        else if (IsStageComplete(Stage2Complete))
        {
            SetBackground(new Color(0.3529412f, 0.7098039f, 0.4078431f));
            SetIconAlpha(0.3f);
        }
        else if (IsStageComplete(Stage1Complete))
        {
            SetBackground(new Color(0.4941176f, 0.4588235f, 1f));
            SetIconAlpha(0.3f);
        }
        else
        {
            // Цвет по умолчанию
            SetBackground(new Color(0.1372549f, 0.5947402f, 0.7450981f));
            SetIconAlpha(0.3f);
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

    // Вспомогательный метод для безопасного изменения альфа-канала иконки
    private void SetIconAlpha(float alphaValue)
    {
        if (IconCreditsButton != null)
        {
            Color currentColor = IconCreditsButton.color;
            IconCreditsButton.color = new Color(currentColor.r, currentColor.g, currentColor.b, alphaValue);
        }
    }
}
