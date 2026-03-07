using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Unity.VisualScripting;

public class TouchingSpheresNextGroup : MonoBehaviour
{
    private AudioSource LevelCompleteSound;     

    [SerializeField] AudioClip LevelCompleteClip;
    [SerializeField] GameObject sphereBlue;
    [SerializeField] GameObject sphereRed;
    [SerializeField] GameObject LevelCompleteNOTALLSHARDSPanel;
    [SerializeField] GameObject THEGAMEALLOVERPanel;
    [SerializeField] GameObject[] SpheresVFX;
    [SerializeField] Collider colliderBlue;
    [SerializeField] Collider colliderRed;
    [SerializeField] Collider[] EnemiesCollider;
    [SerializeField] Button PauseButton;
    [SerializeField] GameObject VirtualButtons;
    [SerializeField] GameObject[] Group;
    [SerializeField] GameObject Timer;

    public BlueSphereController blueSphereController;
    public RedSphereController redSphereController;

    public string OpenCartoonButton;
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

        if (Group[0].activeSelf)            //group 1
        {
            Group[0].SetActive(false);
            Group[1].SetActive(true);
            hasCollided = true;
        }

        else if (Group[1].activeSelf)            //group 2
        {
            Group[1].SetActive(false);
            Group[2].SetActive(true);
            hasCollided = true;
        }

        else if (Group[2].activeSelf)                //group 3
        {
            Group[2].SetActive(false);
            Group[3].SetActive(true);
            hasCollided = true;
        }

        else if (Group[3].activeSelf)                //group 4
        {
            Group[3].SetActive(false);
            Group[4].SetActive(true);
            hasCollided = true;
        }

        else if (Group[4].activeSelf)               //group 5
        {
            Group[4].SetActive(false);
            Group[5].SetActive(true);
            hasCollided = true;
        }

        else if (Group[5].activeSelf)             //group 6
        {
            Group[5].SetActive(false);
            Group[6].SetActive(true);
            hasCollided = true;
        }

        else if (Group[6].activeSelf)              //group 7
        {
            Destroy(Timer);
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
                StartCoroutine(TouchingSpheresNOTALLSHARDSCOLLECTESCoroutine());
            }
        }

        else if (Group[7].activeSelf)                    // Bonus Group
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
                StartCoroutine(TouchingSpheresTHEGAMEALLOVERCoroutine());
                PlayerPrefs.SetInt(OpenCartoonButton, 1);
            }
        }

    }
    

    IEnumerator TouchingSpheresNOTALLSHARDSCOLLECTESCoroutine()
    {
        blueSphereController.DisableControl();
        redSphereController.DisableControl();
        yield return new WaitForSeconds(3f);
        Destroy(sphereBlue);
        Destroy(sphereRed);
        LevelCompleteNOTALLSHARDSPanel.SetActive(true);
    }

    IEnumerator TouchingSpheresTHEGAMEALLOVERCoroutine()
    {
        blueSphereController.DisableControl();
        redSphereController.DisableControl();
        yield return new WaitForSeconds(3f);
        Destroy(sphereBlue);
        Destroy(sphereRed);
        THEGAMEALLOVERPanel.SetActive(true);
    }


    public void Sound()

    {
        LevelCompleteSound.clip = LevelCompleteClip;
        LevelCompleteSound.Play();

    }

}
