using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BonusLevelTeleport : MonoBehaviour
{
    private AudioSource EnterBonusLevelSound;
    [SerializeField] private string BonusName;

    [SerializeField] AudioClip EnterBonusLevelClip;
    [SerializeField] GameObject sphereBlue;
    [SerializeField] GameObject sphereRed;
    [SerializeField] GameObject EnterBonusLevelVFX;
    [SerializeField] GameObject VirtualButtons;
    [SerializeField] Collider colliderBlue;
    [SerializeField] Collider colliderRed;

    public string OpenBonusLevel;
    public string OpenNextLevel;
    public string StarsInLevel;
    private string LevelTabKey = "Level Tab Key";
    public BlueSphereController blueSphereController;
    public RedSphereController redSphereController;

    private bool hasCollided = false;

    void Start()
    {
        EnterBonusLevelSound = GetComponent<AudioSource>();
        if (EnterBonusLevelSound == null)
        {
            EnterBonusLevelSound = gameObject.AddComponent<AudioSource>();
        }

        // Найти объекты по тегам
        sphereBlue = GameObject.FindGameObjectWithTag("Blue Sphere");
        sphereRed = GameObject.FindGameObjectWithTag("Red Sphere");

        if (sphereBlue == null || sphereRed == null)
        {
            Debug.LogError("Один из объектов не найден по тегу!");
            return;
        }

        colliderBlue = sphereBlue.GetComponent<Collider>();
        colliderRed = sphereRed.GetComponent<Collider>();

        if (colliderBlue == null || colliderRed == null)
        {
            Debug.LogError("Один из объектов не имеет Collider!");
        }
    }

    private void OnTriggerEnter(Collider sphere)
    {
        if (sphere.tag == "Blue Sphere" || sphere.tag == "Red Sphere")  
        {
            OnSpheresTouch();
        }
    }

    void OnSpheresTouch()
    {
            EnterBonusLevelVFX.SetActive(true);
            hasCollided = true;
            Sound();
            Destroy(colliderBlue);
            Destroy(colliderRed);
            VirtualButtons.SetActive(false);
            StartCoroutine(TouchingSpheresCoroutine());
            PlayerPrefs.DeleteKey(LevelTabKey);
            PlayerPrefs.SetInt(OpenBonusLevel, 1);
            PlayerPrefs.SetInt(OpenNextLevel, 1);

            if (ScoreManager.scoreAmount >= ScoreManager.TargetStarBronze)
            {
                    PlayerPrefs.SetInt(StarsInLevel, 1);
                    PlayerPrefs.Save();
            }

            if (ScoreManager.scoreAmount >= ScoreManager.TargetStarSilver && ScoreManager.scoreAmount != ScoreManager.TargetStarGold && ScoreManager.scoreAmount != ScoreManager.TargetStarPlatinum)
            {
                    PlayerPrefs.SetInt(StarsInLevel, 2);
                    PlayerPrefs.Save();
            }

            if (ScoreManager.scoreAmount >= ScoreManager.TargetStarGold && ScoreManager.scoreAmount != ScoreManager.TargetStarPlatinum)
            {
                    PlayerPrefs.SetInt(StarsInLevel, 3);
                    PlayerPrefs.Save();
            }

            if (ScoreManager.scoreAmount >= ScoreManager.TargetStarPlatinum)
            {
                PlayerPrefs.SetInt(StarsInLevel, 4);
                PlayerPrefs.Save();
            }
        }

    IEnumerator TouchingSpheresCoroutine()
    {
        blueSphereController.DisableControl();
        redSphereController.DisableControl();
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(BonusName);
        Destroy(sphereBlue);
        Destroy(sphereRed);
    }

    public void Sound()

    {
        EnterBonusLevelSound.clip = EnterBonusLevelClip;
        EnterBonusLevelSound.Play();

    }
}


