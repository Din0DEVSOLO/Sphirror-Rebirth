using UnityEngine;

public class LevelTab : MonoBehaviour
{
    private string LevelTabKey = "Level Tab Key";

    [SerializeField] GameObject LevelTabGO;

    private void Awake()
    {
        if (PlayerPrefs.HasKey(LevelTabKey))
        {
            LevelTabGO.SetActive(false);
        }
        else LevelTabGO.SetActive(true);
    }

    void Start()
    {
         PlayerPrefs.SetInt(LevelTabKey, 1);
    }

   
}
