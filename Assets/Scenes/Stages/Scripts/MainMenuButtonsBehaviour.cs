using UnityEngine;

public class MainMenuButtonsBehaviour : MonoBehaviour
{
    [SerializeField] GameObject[] HomeButton;

    [SerializeField] string[] OpenedLevels;


    private void Start()
    {
        if (PlayerPrefs.HasKey(OpenedLevels[0]))
        {
            HomeButton[0].SetActive(true);
        }
        else HomeButton[0].SetActive(false);


        if (PlayerPrefs.HasKey(OpenedLevels[1]))
        {
            HomeButton[1].SetActive(true);
        }
        else HomeButton[1].SetActive(false);


        if (PlayerPrefs.HasKey(OpenedLevels[2]))
        {
            HomeButton[2].SetActive(true);
        }
        else HomeButton[2].SetActive(false);


        if (PlayerPrefs.HasKey(OpenedLevels[3]))
        {
            HomeButton[3].SetActive(true);
        }
        else HomeButton[3].SetActive(false);
    }

}

