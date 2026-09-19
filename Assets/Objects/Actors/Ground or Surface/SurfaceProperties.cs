using System.Collections.Generic;
using UnityEngine;


public class SurfaceProperties : MonoBehaviour
{
    [Header("Модификаторы поверхности (1 = по умолчанию)")]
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
            blue.slipperiness = targetSlipperiness;
            return; // Выходим, так как объект распознан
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
        // Возвращаем родные настройки СИНЕЙ сфере при выходе с пола
        BlueSphereController blue = other.GetComponent<BlueSphereController>();
        if (blue != null && bluePlayers.TryGetValue(blue, out OriginalSettings blueBackup))
        {
            blue.playerSpeed = blueBackup.speed;
            blue.jumpHeight = blueBackup.jump;
            blue.gravityValue = blueBackup.gravity;
            blue.slipperiness = blueBackup.slipperiness;
            bluePlayers.Remove(blue);
            return;
        }

        // Возвращаем родные настройки КРАСНОЙ сфере при выходе с пола
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && redPlayers.TryGetValue(red, out OriginalSettings redBackup))
        {
            red.playerSpeed = redBackup.speed;
            red.jumpHeight = redBackup.jump;
            red.gravityValue = redBackup.gravity;
            red.slipperiness = redBackup.slipperiness;
            redPlayers.Remove(red);
        }
    }

    private void OnDisable()
    {
        // Безопасный сброс для всех сфер, если пол отключили или удалили во время игры
        foreach (var pair in bluePlayers)
        {
            if (pair.Key != null)
            {
                pair.Key.playerSpeed = pair.Value.speed;
                pair.Key.jumpHeight = pair.Value.jump;
                pair.Key.gravityValue = pair.Value.gravity;
                pair.Key.slipperiness = pair.Value.slipperiness;
            }
        }
        bluePlayers.Clear();

        foreach (var pair in redPlayers)
        {
            if (pair.Key != null)
            {
                pair.Key.playerSpeed = pair.Value.speed;
                pair.Key.jumpHeight = pair.Value.jump;
                pair.Key.gravityValue = pair.Value.gravity;
                pair.Key.slipperiness = pair.Value.slipperiness;
            }
        }
        redPlayers.Clear();
    }
}
