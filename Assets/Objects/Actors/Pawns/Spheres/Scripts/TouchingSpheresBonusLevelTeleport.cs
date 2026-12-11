using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TouchingSpheresBonusLevelTeleport : MonoBehaviour
{
    private AudioSource audioSource;

    [Header("Audio")]
    [SerializeField] private AudioClip LevelCompleteClip;
    [SerializeField] private AudioClip EnterBonusLevelClip;

    [Header("Scene")]
    [SerializeField] private string BonusName;

    [Header("Objects")]
    [SerializeField] private GameObject sphereBlue;
    [SerializeField] private GameObject sphereRed;
    [SerializeField] private GameObject LevelCompletePanel;
    [SerializeField] private GameObject VirtualButtons;

    [Header("Effects")]
    [SerializeField] private GameObject[] SpheresVFX;
    [SerializeField] private GameObject EnterBonusLevelVFX;

    [Header("Colliders")]
    [SerializeField] private Collider colliderBlue;
    [SerializeField] private Collider colliderRed;
    [SerializeField] private Collider[] EnemiesCollider;

    [Header("UI")]
    [SerializeField] private Button PauseButton;

    [Header("Controllers")]
    public BlueSphereController blueSphereController;
    public RedSphereController redSphereController;

    [Header("PlayerPrefs")]
    public string OpenBonusLevel;
    public string OpenNextLevel;
    public string PreviousStageComplete;
    public string StageComplete;
    public string StarsInLevel;

    private string LevelTabKey = "Level Tab Key";
    private bool hasCollided = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        sphereBlue = GameObject.FindGameObjectWithTag("Blue Sphere");
        sphereRed = GameObject.FindGameObjectWithTag("Red Sphere");

        if (sphereBlue == null || sphereRed == null)
        {
            Debug.LogError("Одна из сфер не найдена!");
            return;
        }

        colliderBlue = sphereBlue.GetComponent<Collider>();
        colliderRed = sphereRed.GetComponent<Collider>();

        if (colliderBlue == null || colliderRed == null)
        {
            Debug.LogError("У одной из сфер отсутствует Collider!");
        }
    }

    private void Update()
    {
        if (hasCollided)
            return;

        if (colliderBlue != null &&
            colliderRed != null &&
            colliderBlue.bounds.Intersects(colliderRed.bounds))
        {
            OnSpheresTouch();
        }
    }

    private void OnSpheresTouch()
    {
        hasCollided = true;

        if (ScoreManager.scoreAmount >= ScoreManager.TargetStarPlatinum)
        {
            CompleteWithBonusLevel();
        }
        else
        {
            CompleteNormalLevel();
        }
    }

    private void CompleteNormalLevel()
    {
        PlayerPrefs.DeleteKey(LevelTabKey);
        PlayerPrefs.DeleteKey(PreviousStageComplete);

        PlayerPrefs.SetInt(StageComplete, 1);
        PlayerPrefs.SetInt(OpenNextLevel, 1);
        PlayerPrefs.Save();

        foreach (var col in EnemiesCollider)
        {
            if (col != null)
                col.enabled = false;
        }

        foreach (var vfx in SpheresVFX)
        {
            if (vfx != null)
                vfx.SetActive(true);
        }

        Destroy(colliderBlue);
        Destroy(colliderRed);

        if (PauseButton != null)
            PauseButton.interactable = false;

        if (VirtualButtons != null)
            VirtualButtons.SetActive(false);

        PlayLevelCompleteSound();

        StartCoroutine(NormalLevelCoroutine());
    }

    private void CompleteWithBonusLevel()
    {
        PlayerPrefs.DeleteKey(LevelTabKey);

        PlayerPrefs.SetInt(OpenBonusLevel, 1);
        PlayerPrefs.SetInt(OpenNextLevel, 1);

        SaveStars();

        PlayerPrefs.Save();

        if (EnterBonusLevelVFX != null)
            EnterBonusLevelVFX.SetActive(true);

        Destroy(colliderBlue);
        Destroy(colliderRed);

        if (VirtualButtons != null)
            VirtualButtons.SetActive(false);

        if (PauseButton != null)
            PauseButton.interactable = false;

        PlayBonusLevelSound();

        StartCoroutine(BonusLevelCoroutine());
    }

    private void SaveStars()
    {
        if (ScoreManager.scoreAmount >= ScoreManager.TargetStarBronze)
            PlayerPrefs.SetInt(StarsInLevel, 1);

        if (ScoreManager.scoreAmount >= ScoreManager.TargetStarSilver)
            PlayerPrefs.SetInt(StarsInLevel, 2);

        if (ScoreManager.scoreAmount >= ScoreManager.TargetStarGold)
            PlayerPrefs.SetInt(StarsInLevel, 3);

        if (ScoreManager.scoreAmount >= ScoreManager.TargetStarPlatinum)
            PlayerPrefs.SetInt(StarsInLevel, 4);
    }

    private IEnumerator NormalLevelCoroutine()
    {
        blueSphereController.DisableControl();
        redSphereController.DisableControl();

        yield return new WaitForSeconds(3f);

        Destroy(sphereBlue);
        Destroy(sphereRed);

        if (LevelCompletePanel != null)
            LevelCompletePanel.SetActive(true);
    }

    private IEnumerator BonusLevelCoroutine()
    {
        blueSphereController.DisableControl();
        redSphereController.DisableControl();

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene(BonusName);
    }

    private void PlayLevelCompleteSound()
    {
        if (LevelCompleteClip == null)
            return;

        audioSource.clip = LevelCompleteClip;
        audioSource.Play();
    }

    private void PlayBonusLevelSound()
    {
        if (EnterBonusLevelClip == null)
            return;

        audioSource.clip = EnterBonusLevelClip;
        audioSource.Play();
    }
}