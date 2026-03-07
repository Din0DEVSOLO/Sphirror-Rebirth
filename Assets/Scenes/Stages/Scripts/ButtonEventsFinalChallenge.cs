using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonEventsFinalChallenge : MonoBehaviour
{
    [SerializeField] Image[] stars;
    public string Stars;
    [HideInInspector] public ScoreManager _scoreManager;


    void Awake()
    {
        stars = GetComponentsInChildren<Image>();
    }

    void Start()
    {
        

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

        if (PlayerPrefs.GetInt(Stars) == 5)
        {
            stars[0].color = new Color(0.8f, 0.5f, 0.2f, stars[0].color.a);
            stars[1].color = new Color(0.75f, 0.75f, 0.75f, stars[1].color.a);
            stars[2].color = new Color(1.0f, 0.84f, 0.0f, stars[2].color.a);
            stars[3].color = new Color(0.9f, 0.89f, 0.89f, stars[3].color.a);
            stars[4].color = new Color(0f, 1f, 0.1782589f, stars[4].color.a);
        }

        if (PlayerPrefs.GetInt(Stars) == 6)
        {
            stars[0].color = new Color(0.8f, 0.5f, 0.2f, stars[0].color.a);
            stars[1].color = new Color(0.75f, 0.75f, 0.75f, stars[1].color.a);
            stars[2].color = new Color(1.0f, 0.84f, 0.0f, stars[2].color.a);
            stars[3].color = new Color(0.9f, 0.89f, 0.89f, stars[3].color.a);
            stars[4].color = new Color(0f, 1f, 0.1782589f, stars[4].color.a);
            stars[5].color = new Color(1f, 0f, 0.06511307f, stars[5].color.a);
        }

        if (PlayerPrefs.GetInt(Stars) == 7)
        {
            stars[0].color = new Color(0.8f, 0.5f, 0.2f, stars[0].color.a);
            stars[1].color = new Color(0.75f, 0.75f, 0.75f, stars[1].color.a);
            stars[2].color = new Color(1.0f, 0.84f, 0.0f, stars[2].color.a);
            stars[3].color = new Color(0.9f, 0.89f, 0.89f, stars[3].color.a);
            stars[4].color = new Color(0f, 1f, 0.1782589f, stars[4].color.a);
            stars[5].color = new Color(1f, 0f, 0.06511307f, stars[5].color.a);
            stars[6].color = new Color(1f, 0f, 0.8999224f, stars[6].color.a);

        }

        if (PlayerPrefs.GetInt(Stars) == 8)
        {
            stars[0].color = new Color(0.8f, 0.5f, 0.2f, stars[0].color.a);
            stars[1].color = new Color(0.75f, 0.75f, 0.75f, stars[1].color.a);
            stars[2].color = new Color(1.0f, 0.84f, 0.0f, stars[2].color.a);
            stars[3].color = new Color(0.9f, 0.89f, 0.89f, stars[3].color.a);
            stars[4].color = new Color(0f, 1f, 0.1782589f, stars[4].color.a);
            stars[5].color = new Color(1f, 0f, 0.06511307f, stars[5].color.a);
            stars[6].color = new Color(1f, 0f, 0.8999224f, stars[6].color.a);
            stars[7].color = new Color(1f, 0.9322505f, 1f, stars[7].color.a);
        }


    }

}
