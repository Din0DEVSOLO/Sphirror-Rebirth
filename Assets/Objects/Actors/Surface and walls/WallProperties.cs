using System.Collections.Generic;
using UnityEngine;

public class WallTriggerProperties : MonoBehaviour
{
    [Tooltip("Множитель скорости (например, 0 — шарик намертво прилипнет к стене, 2 — ускорится)")]
    [SerializeField] private float speedMultiplier = 1f;

    [Tooltip("Множитель прыжка (например, 0 — запретит прыгать от стены, 3 — позволит сделать мощный отскок вверх)")]
    [SerializeField] private float jumpMultiplier = 1f;

    [Tooltip("Множитель гравитации (например, 0 — отключит гравитацию, и шарик не будет сползать со стены вниз)")]
    [SerializeField] private float gravityMultiplier = 1f;

    // Словари для хранения исходных настроек вошедших персонажей
    private Dictionary<BlueSphereController, OriginalSettings> bluePlayers = new Dictionary<BlueSphereController, OriginalSettings>();
    private Dictionary<RedSphereController, OriginalSettings> redPlayers = new Dictionary<RedSphereController, OriginalSettings>();

    private struct OriginalSettings
    {
        public float speed;
        public float jump;
        public float gravity;
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. Проверяем СИНЮЮ сферу
        BlueSphereController blue = other.GetComponent<BlueSphereController>();
        if (blue != null && !bluePlayers.ContainsKey(blue))
        {
            bluePlayers.Add(blue, new OriginalSettings
            {
                speed = blue.playerSpeed,
                jump = blue.jumpHeight,
                gravity = blue.gravityValue
            });

            blue.playerSpeed *= speedMultiplier;
            blue.jumpHeight *= jumpMultiplier;
            blue.gravityValue *= gravityMultiplier;
        }

        // 2. Проверяем КРАСНУЮ сферу
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && !redPlayers.ContainsKey(red))
        {
            redPlayers.Add(red, new OriginalSettings
            {
                speed = red.playerSpeed,
                jump = red.jumpHeight,
                gravity = red.gravityValue
            });

            red.playerSpeed *= speedMultiplier;
            red.jumpHeight *= jumpMultiplier;
            red.gravityValue *= gravityMultiplier;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Возвращаем настройки СИНЕЙ сфере при отходе от стены
        BlueSphereController blue = other.GetComponent<BlueSphereController>();
        if (blue != null && bluePlayers.ContainsKey(blue))
        {
            OriginalSettings original = bluePlayers[blue];
            blue.playerSpeed = original.speed;
            blue.jumpHeight = original.jump;
            blue.gravityValue = original.gravity;

            bluePlayers.Remove(blue);
        }

        // Возвращаем настройки КРАСНОЙ сфере при отходе от стены
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && redPlayers.ContainsKey(red))
        {
            OriginalSettings original = redPlayers[red];
            red.playerSpeed = original.speed;
            red.jumpHeight = original.jump;
            red.gravityValue = original.gravity;

            redPlayers.Remove(red);
        }
    }
}

