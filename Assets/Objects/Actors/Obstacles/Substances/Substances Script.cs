using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SubstancesScript : MonoBehaviour
{
    [SerializeField] private float speedMultiplier;

    [SerializeField] private float jumpMultiplier;

    [Range(0.01f, 1f)][SerializeField] private float targetSlipperiness;

    private AudioSource SubstanceSoundSource;

    [SerializeField] AudioClip SubstanceSoundClip;



   private void Awake()
    {
        SubstanceSoundSource = GetComponent<AudioSource>();
        if (SubstanceSoundSource == null)
        {
            SubstanceSoundSource = gameObject.AddComponent<AudioSource>();
        }
    }



    // Словари для хранения исходных настроек вошедших персонажей (Синих и Красных)
    private Dictionary<BlueSphereController, OriginalSettings> bluePlayers = new Dictionary<BlueSphereController, OriginalSettings>();
    private Dictionary<RedSphereController, OriginalSettings> redPlayers = new Dictionary<RedSphereController, OriginalSettings>();

    // Структура для сохранения "заводских" настроек
    private struct OriginalSettings
    {
        public float speed;
        public float jump;

    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. Проверяем, наступила ли СИНЯЯ сфера
        BlueSphereController blue = other.GetComponent<BlueSphereController>();
        if (blue != null && !bluePlayers.ContainsKey(blue))
        {
            // Запоминаем базовые настройки синей сферы
            bluePlayers.Add(blue, new OriginalSettings
            {
                speed = blue.playerSpeed,
                jump = blue.jumpHeight,
            });

            // Применяем модификаторы этого пола к синей сфере
            blue.playerSpeed *= speedMultiplier;
            blue.jumpHeight *= jumpMultiplier;
            blue.slipperiness = targetSlipperiness;
        }

        // 2. Проверяем, наступила ли КРАСНАЯ сфера
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && !redPlayers.ContainsKey(red))
        {
            // Запоминаем базовые настройки красной сферы
            redPlayers.Add(red, new OriginalSettings
            {
                speed = red.playerSpeed,
                jump = red.jumpHeight,
            });

            // Применяем модификаторы этого пола к красной сфере
            red.playerSpeed *= speedMultiplier;
            red.jumpHeight *= jumpMultiplier;
            red.slipperiness = targetSlipperiness;
        }

        SubstanceSoundSource.clip = SubstanceSoundClip;
        SubstanceSoundSource.Play();

    }

    private void OnTriggerExit(Collider other)
    {
        // Возвращаем исходные настройки СИНЕЙ сфере при выходе
        BlueSphereController blue = other.GetComponent<BlueSphereController>();
        if (blue != null && bluePlayers.ContainsKey(blue))
        {
            OriginalSettings original = bluePlayers[blue];
            blue.playerSpeed = original.speed;
            blue.jumpHeight = original.jump;
            blue.slipperiness = targetSlipperiness;
            bluePlayers.Remove(blue); // Удаляем из списка отслеживания
        }

        // Возвращаем исходные настройки КРАСНОЙ сфере при выходе
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && redPlayers.ContainsKey(red))
        {
            OriginalSettings original = redPlayers[red];
            red.playerSpeed = original.speed;
            red.jumpHeight = original.jump;
            red.slipperiness = targetSlipperiness;

            redPlayers.Remove(red); // Удаляем из списка отслеживания
        }
    }
}

