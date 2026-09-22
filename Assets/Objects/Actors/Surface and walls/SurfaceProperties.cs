using System.Collections.Generic;
using UnityEngine;

public class SurfaceProperties : MonoBehaviour
{
    [Tooltip("Множитель скорости (например, 0.4 для грязи, 1.5 для ускорителя)")]
    [SerializeField] private float speedMultiplier = 1f;

    [Tooltip("Множитель прыжка (например, 2.5 для батута, 0 для запрета прыжков)")]
    [SerializeField] private float jumpMultiplier = 1f;

    [Tooltip("Множитель гравитации (например, 0.5 для зоны низкой гравитации)")]
    [SerializeField] private float gravityMultiplier = 1f;

    [Tooltip("Степень скользкости зоны (1 = обычный пол, 0.1 = очень скользкий лед)")]
    [Range(0.01f, 1f)][SerializeField] private float targetSlipperiness = 1f;

    // Словари для хранения исходных настроек вошедших персонажей (Синих и Красных)
    private Dictionary<BlueSphereController, OriginalSettings> bluePlayers = new Dictionary<BlueSphereController, OriginalSettings>();
    private Dictionary<RedSphereController, OriginalSettings> redPlayers = new Dictionary<RedSphereController, OriginalSettings>();

    // Структура для сохранения "заводских" настроек
    private struct OriginalSettings
    {
        public float speed;
        public float jump;
        public float gravity;
        public float slipperiness;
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
                gravity = blue.gravityValue,
                slipperiness = blue.slipperiness
            });

            // Применяем модификаторы этого пола к синей сфере
            blue.playerSpeed *= speedMultiplier;
            blue.jumpHeight *= jumpMultiplier;
            blue.gravityValue *= gravityMultiplier;
            blue.slipperiness = targetSlipperiness; // Присваиваем скользкость напрямую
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
                gravity = red.gravityValue,
                slipperiness = red.slipperiness
            });

            // Применяем модификаторы этого пола к красной сфере
            red.playerSpeed *= speedMultiplier;
            red.jumpHeight *= jumpMultiplier;
            red.gravityValue *= gravityMultiplier;
            red.slipperiness = targetSlipperiness;
        }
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
            blue.gravityValue = original.gravity;
            blue.slipperiness = original.slipperiness;

            bluePlayers.Remove(blue); // Удаляем из списка отслеживания
        }

        // Возвращаем исходные настройки КРАСНОЙ сфере при выходе
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && redPlayers.ContainsKey(red))
        {
            OriginalSettings original = redPlayers[red];
            red.playerSpeed = original.speed;
            red.jumpHeight = original.jump;
            red.gravityValue = original.gravity;
            red.slipperiness = original.slipperiness;

            redPlayers.Remove(red); // Удаляем из списка отслеживания
        }
    }
}

