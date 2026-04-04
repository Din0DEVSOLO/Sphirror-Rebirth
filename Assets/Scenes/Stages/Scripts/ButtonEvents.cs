using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonEvents : MonoBehaviour
{
    [SerializeField] Image[] stars;
    [SerializeField] Image GemImage;
    [SerializeField] GameObject LoadingScreen;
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

    void Awake()
    {
        stars = GetComponentsInChildren<Image>();
    }

    void Start()
    {
        if (PlayerPrefs.GetInt(OpenNextLevel) == 1)
        {
            btn.interactable = true;
        }

        if (PlayerPrefs.GetInt(Stars) == 1)
        {
            stars[1].color = new Color(0.8f, 0.5f, 0.2f, stars[1].color.a);
        }

        if (PlayerPrefs.GetInt(Stars) == 2)
        {
            stars[1].color = new Color(0.8f, 0.5f, 0.2f, stars[1].color.a);
            stars[2].color = new Color(0.75f, 0.75f, 0.75f, stars[2].color.a);
        }

        if (PlayerPrefs.GetInt(Stars) == 3)
        {
            stars[1].color = new Color(0.8f, 0.5f, 0.2f, stars[1].color.a);
            stars[2].color = new Color(0.75f, 0.75f, 0.75f, stars[2].color.a);
            stars[3].color = new Color(1.0f, 0.84f, 0.0f, stars[3].color.a);
        }

        if (PlayerPrefs.GetInt(Stars) == 4)
        {
            stars[1].color = new Color(0.8f, 0.5f, 0.2f, stars[1].color.a);
            stars[2].color = new Color(0.75f, 0.75f, 0.75f, stars[2].color.a);
            stars[3].color = new Color(1.0f, 0.84f, 0.0f, stars[3].color.a);
            stars[4].color = new Color(0.9f, 0.89f, 0.89f, stars[4].color.a);
        }

        if (PlayerPrefs.GetInt(Gem) == 1)
        {
            GemImage.color = GemColor;
        }

    }

}
