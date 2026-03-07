using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class HoleScript : MonoBehaviour
{
    [SerializeField] AudioClip clip;

    private AudioSource HoleSound;

    [SerializeField] private string SceneName;


    private void Start()
    {
        HoleSound = GetComponent<AudioSource>();
        if (HoleSound == null)
        {
            HoleSound = gameObject.AddComponent<AudioSource>();
        }
    }

        IEnumerator OnTriggerEnter(Collider sphere)
        {
            if (sphere.CompareTag("Blue Sphere") || sphere.CompareTag("Red Sphere"))
            {
                Destroy(sphere.gameObject); // удаляет объект, вошедший в триггер
                HoleSound.clip = clip;
                HoleSound.Play();
                yield return new WaitForSeconds(1);
                SceneManager.LoadScene(SceneName);
            }
        }
    }

