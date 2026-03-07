using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuControll : MonoBehaviour
{
    private AudioSource ButtonSound;
    [SerializeField] AudioClip ButtonClip;
    [SerializeField] AudioClip Button2Clip;
    [SerializeField] AudioClip WarningSound;
    [SerializeField] AudioClip VolumeSound;
    [SerializeField] GameObject WP;
    [SerializeField] GameObject RP;

    private void Start()
    {
        ButtonSound = GetComponent<AudioSource>();
        if (ButtonSound == null)
        {
            ButtonSound = gameObject.AddComponent<AudioSource>();
        }
    }

    public void TutorialPressed()
    {
        SceneManager.LoadScene("Tutorial");
    }

    public void Sound()

    {
        ButtonSound.clip = ButtonClip;
        ButtonSound.Play();
    }

    public void Sound2()
    {
        ButtonSound.clip = Button2Clip;
        ButtonSound.Play();
    }

    public void SoundWarning()
    {
        ButtonSound.clip = WarningSound;
        ButtonSound.Play();
    }

    public void Volume()
    {
        ButtonSound.clip = VolumeSound;
        ButtonSound.Play();
    }

    public void WarningPanel()
    {
        WP.SetActive(true);
    }

    public void HideWarningPanel()
    {
        WP.SetActive(false);
    }

    public void HideRPPanel()
    {
        RP.SetActive(false);
    }

    public void SettingsResetPressed() // For Settings Menu NOT for DEV!!!
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("ALL KEYS DELETED!");

        /*
        string[] keysToDelete = { "GemsInStock", "keyCoins", "CoinsLeft","GemsInStock","Million",
            "Level 2", "Level 3", "Level 4", "Level 5","Level 6","Level 7","Level 8","Level 9","Level 10",
        "Level 11","Level 12","Level 13","Level 14","Level 15","Level 16","Level 17","Level 18","Level 19","Level 20",
        "Level 21","Level 22","Level 23","Level 24","Level 25","Level 26","Level 27","Level 28", "Level 29","Level 30",
            "Level 31","Level 32","Level 33","Level 34","Level 35","Level 36","Level 37","Level 38","Level 39",
            "Level 40","Level 41","Level 42","Level 43","Level 44","Level 45","Level 46","Level 47","Level 48",
            "Level 49","Level 50","First Play 50","Second Play 50",
            "CartBlueBought", "CartBlue", "CartOrangeBought",
            "CartOrange", "CartGreenBought", "CartGreen","CartRedBought","CartRed","CartYellow",
            "CartYellowBought","CartPink","CartPinkBought", "PandaWithABow", "PandaWithABowBought",
        "PandaWithoutHeadClothes", "Cap", "Bow", "BowRed","BowPurple","BowYellow", "CapWinter", "BowGreen","BowBlue",
            "PandaWithoutTorsoClothes", "Skirt", "Shorts", "ShortsGreen","SkirtBlue","CapBought","BowBought",
        "BowRedBought","BowGreenBought","BowBlueBought","CapWinterBought","SkirtBought","ShortsBought",
        "ShortsGreenBought","SkirtBlueBought","BowPurple", "BowYellow","CapWinterRed","BowPurpleBought",
        "BowYellowBought","BowOrangeBought","CapWinterRedBought","CapWinterRed","CapWinterGreen",
            "CapWinterGreenBought","CapWinterBlue","CapWinterBlueBought", "CapWinterPurple",
            "CapWinterPurpleBought","CapWinterOrange","CapWinterOrangeBought","SkirtYellow","SkirtYellowBought",
        "SkirtGreen","SkirtGreenBought","Flower","FlowerBought","PharaonHat","PharaonHatBought","AntiqueWreath",
        "AntiqueWreathBought","ChinaHat","ChinaHatBought","CartSphirror","CartSphirrorBought","CartPurple",
        "CartDarkBlue","CartSalad","ShortsBlue","ShortsPinkBlue","CapGreen","SkirtOcean","SkirtPurple","SkirtRed",
        "SheriffHat","FirstTimeTutorial"};

        foreach (string key in keysToDelete)
        {
            PlayerPrefs.DeleteKey(key);
        }
        */
        RP.SetActive(true);
        WP.SetActive(false);
    }

    public void ExitPressed()
    {
#if UNITY_EDITOR

        UnityEditor.EditorApplication.isPlaying = false;
        Debug.Log("Exit pressed");

#else

        Application.Quit();
        

#endif
    }

    public void StagesPressed()
    {
        SceneManager.LoadScene("Stages"); 
    }

    public void CreditsPressed()
    {
        SceneManager.LoadScene("Credits");
    }

    public void CartoonPressed()
    {
        SceneManager.LoadScene("Cartoon");
    }
}

