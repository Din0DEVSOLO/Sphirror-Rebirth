using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonEvents : MonoBehaviour
{
    [Header("Звезды (Перетащить 4 объекта по порядку: Бронза, Серебро, Золото, Платина)")]
    [SerializeField] private Image[] stars;

    [SerializeField] private Image GemImage;
    [SerializeField] private GameObject LoadingScreen;
    [SerializeField] private GameObject GemMenuModel;

    public string Stars;
    public string Gem;
    [HideInInspector] public ScoreManager _scoreManager;
    public Button btn;

    [SerializeField] private string SceneName;
    [SerializeField] private Color GemColor;
    public string OpenNextLevel;

    public void LevelPressed()
    {
        if (LoadingScreen != null)
        {
            LoadingScreen.SetActive(true);
        }
        SceneManager.LoadScene(SceneName);
    }

    void Start()
    {
        // Проверка разблокировки кнопки уровня
        if (btn != null)
        {
            btn.interactable = (PlayerPrefs.GetInt(OpenNextLevel) == 1);
        }

        // Проверяем, что массив звезд заполнен правильно
        if (stars == null || stars.Length < 4)
        {
            Debug.LogError($"[ButtonEvents] На объекте {gameObject.name} не настроен массив звезд в инспекторе!");
            return;
        }

        // ШАГ 1: Принудительный сброс всех звезд в неактивный цвет (темный и полупрозрачный),
        // точно так же, как мы делали в ScoreManager.
        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] != null)
            {
                stars[i].color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
            }
        }

        // ШАГ 2: Окрашивание заработанных звезд в зависимости от рекорда с альфой 1.0f
        int earnedStars = PlayerPrefs.GetInt(Stars, 0);

        if (earnedStars == 1)
        {
            if (stars[0] != null) stars[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
        }
        else if (earnedStars == 2)
        {
            if (stars[0] != null) stars[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (stars[1] != null) stars[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
        }
        else if (earnedStars == 3)
        {
            if (stars[0] != null) stars[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (stars[1] != null) stars[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (stars[2] != null) stars[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
        }
        else if (earnedStars == 4)
        {
            if (stars[0] != null) stars[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (stars[1] != null) stars[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (stars[2] != null) stars[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (stars[3] != null) stars[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
        }

        // ШАГ 3: Логика отображения самоцвета
        if (PlayerPrefs.GetInt(Gem, 0) == 1)
        {
            if (GemImage != null)
            {
                GemImage.color = GemColor;
            }
            if (GemMenuModel != null)
            {
                GemMenuModel.SetActive(true);
            }
        }
    }
}
