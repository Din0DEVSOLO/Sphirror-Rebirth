using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TouchingSpheres : MonoBehaviour
{
    private AudioSource LevelCompleteSound;

    [SerializeField] AudioClip LevelCompleteClip;
    [SerializeField] GameObject sphereBlue;
    [SerializeField] GameObject sphereRed;
    [SerializeField] GameObject LevelCompletePanel;
    [SerializeField] GameObject[] SpheresVFX;
    [SerializeField] Collider colliderBlue;
    [SerializeField] Collider colliderRed;
    [SerializeField] Collider[] EnemiesCollider;
    [SerializeField] Button PauseButton;
    [SerializeField] GameObject VirtualButtons;

    public BlueSphereController blueSphereController;
    public RedSphereController redSphereController;

    public string OpenNextLevel;
    public string PreviousStageComplete;
    public string StageComplete;
    private string LevelTabKey = "Level Tab Key";

    private bool hasCollided = false;

    void Start()
    {
        LevelCompleteSound = GetComponent<AudioSource>();
        if (LevelCompleteSound == null)
        {
            LevelCompleteSound = gameObject.AddComponent<AudioSource>();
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

    void Update()
    {
        if (colliderBlue != null && colliderRed != null && !hasCollided)
        {
            if (colliderBlue.bounds.Intersects(colliderRed.bounds))
            {
                OnSpheresTouch();
            }
        }
    }

    void OnSpheresTouch()
    {
        PlayerPrefs.DeleteKey(LevelTabKey);
        PlayerPrefs.DeleteKey(PreviousStageComplete);
        PlayerPrefs.SetInt(StageComplete, 1);
        PlayerPrefs.Save();

       

        foreach (var col in EnemiesCollider)
        {
            if (col != null)
                col.enabled = false;
        }

        for (int i = 0; i <= SpheresVFX.Length; i++)
        {
            SpheresVFX[i].SetActive(true);
            hasCollided = true;
            Sound();
            Destroy(colliderBlue);
            Destroy(colliderRed);
            PauseButton.interactable = false;
            VirtualButtons.SetActive(false);
            StartCoroutine(TouchingSpheresCoroutine());
            PlayerPrefs.SetInt(OpenNextLevel, 1);
        }
    }

    IEnumerator TouchingSpheresCoroutine()
    {
        blueSphereController.DisableControl();
        redSphereController.DisableControl();
        yield return new WaitForSeconds(3f);
        Destroy(sphereBlue);
        Destroy(sphereRed);
        LevelCompletePanel.SetActive(true);
    }


    public void Sound()

    {
        LevelCompleteSound.clip = LevelCompleteClip;
        LevelCompleteSound.Play();

    }
}

