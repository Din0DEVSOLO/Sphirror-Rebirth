using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroControlls : MonoBehaviour
{
    public void MainMaenuPressed()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
