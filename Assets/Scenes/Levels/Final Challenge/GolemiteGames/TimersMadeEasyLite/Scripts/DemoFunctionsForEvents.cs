using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class DemoFunctionsForEvents : MonoBehaviour
{
    [SerializeField] GameObject TimeUp;
    [SerializeField] GameObject ClockSound;
    [SerializeField] GameObject[] Spheres;
    [SerializeField] AudioClip clip;

    private AudioSource FailSound;

    private void Start()
    {
        FailSound = GetComponent<AudioSource>();
        if (FailSound == null)
        {
            FailSound = gameObject.AddComponent<AudioSource>();
        }
        // Убираем вызов DestroySpheres из Start()
    }

    public void TimerEnd()
    {
        // Уничтожаем сферы
        for (int i = 0; i < Spheres.Length; i++)
        {
            Destroy(Spheres[i].gameObject);
        }

        // Воспроизводим звук
        FailSound.clip = clip;
        FailSound.Play();
        ClockSound.SetActive(false);

        // Запускаем корутину только после окончания таймера
        StartCoroutine(DestroySpheres());
    }

    IEnumerator DestroySpheres()
    {
        yield return new WaitForSeconds(1.5f);
        TimeUp.SetActive(true);
    }
}


