using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonEvents : MonoBehaviour
{
    // ИСПРАВЛЕНО: Теперь перетаскиваем звезды вручную в инспекторе (ровно 4 штуки), чтобы избежать NullReference
    [Header("Звезды (Перетащить 4 объекта по порядку: Бронза, Серебро, Золото, Платина)")]
    [SerializeField] Image[] stars;

    [SerializeField] Image GemImage;
    [SerializeField] GameObject LoadingScreen;
    [SerializeField] GameObject GemMenuModel;
    public string Stars;
    public string Gem;
    [HideInInspector] public ScoreManager _scoreManager;
    public Button btn;

    [SerializeField] private string SceneName;

    [SerializeField] Color GemColor;

    public string OpenNextLevel;

    public void LevelPressed()
    {
        SceneManager.LoadScene(SceneName);
        LoadingScreen.SetActive(true);
    }

    // ИСПРАВЛЕНО: Убран метод Awake с GetComponentsInChildren, который собирал лишние Image и ломал массив

    void Start()
    {
        if (PlayerPrefs.GetInt(OpenNextLevel) == 1)
        {
            btn.interactable = true;
        }

        // Проверяем, что массив звезд заполнен правильно, чтобы избежать ошибок в консоли
        if (stars == null || stars.Length < 4)
        {
            Debug.LogError($"[ButtonEvents] На объекте {gameObject.name} не настроен массив звезд в инспекторе!");
            return;
        }

        // ИСПРАВЛЕНО: Индексы изменены на правильные (0, 1, 2, 3), так как массивы начинаются с 0
        if (PlayerPrefs.GetInt(Stars) == 1)
        {
            stars[0].color = new Color(0.8f, 0.5f, 0.2f, stars[0].color.a);
        }

        if (PlayerPrefs.GetInt(Stars) == 2)
        {
            stars[0].color = new Color(0.8f, 0.5f, 0.2f, stars[0].color.a);
            stars[1].color = new Color(0.75f, 0.75f, 0.75f, stars[1].color.a);
        }

        if (PlayerPrefs.GetInt(Stars) == 3)
        {
            stars[0].color = new Color(0.8f, 0.5f, 0.2f, stars[0].color.a);
            stars[1].color = new Color(0.75f, 0.75f, 0.75f, stars[1].color.a);
            stars[2].color = new Color(1.0f, 0.84f, 0.0f, stars[2].color.a);
        }

        if (PlayerPrefs.GetInt(Stars) == 4)
        {
            stars[0].color = new Color(0.8f, 0.5f, 0.2f, stars[0].color.a);
            stars[1].color = new Color(0.75f, 0.75f, 0.75f, stars[1].color.a);
            stars[2].color = new Color(1.0f, 0.84f, 0.0f, stars[2].color.a);
            stars[3].color = new Color(0.9f, 0.89f, 0.89f, stars[3].color.a);
        }

        if (PlayerPrefs.GetInt(Gem) == 1)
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
