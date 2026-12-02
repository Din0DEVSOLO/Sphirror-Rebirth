using System.Collections.Generic;
using UnityEngine;

public class SubstancesScript : MonoBehaviour
{
    [Header("Surface Settings")]
    [SerializeField] private float speedMultiplier = 1f;
    [SerializeField] private float jumpMultiplier = 1f;
    [Range(0.01f, 1f)][SerializeField] private float targetSlipperiness = 1f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip SubstanceSoundClip;
    [Tooltip("Минимальная скорость по оси X, при которой включается звук")]
    [SerializeField] private float minMoveThreshold = 0.05f;

    private AudioSource SubstanceSoundSource;

    private void Awake()
    {
        SubstanceSoundSource = GetComponent<AudioSource>();
        if (SubstanceSoundSource == null)
        {
            SubstanceSoundSource = gameObject.AddComponent<AudioSource>();
        }

        SubstanceSoundSource.playOnAwake = false;
        SubstanceSoundSource.loop = true;
    }

    private Dictionary<BlueSphereController, OriginalSettings> bluePlayers = new Dictionary<BlueSphereController, OriginalSettings>();
    private Dictionary<RedSphereController, OriginalSettings> redPlayers = new Dictionary<RedSphereController, OriginalSettings>();

    // Заменили struct на class, чтобы удобно обновлять lastX прямо в словаре
    private class OriginalSettings
    {
        public float speed;
        public float jump;
        public float slipperiness;
        public Rigidbody rb;
        public float lastX;
    }

    private void Update()
    {
        UpdateMovementSound();
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. Вход СИНЕГО шарика
        BlueSphereController blue = other.GetComponent<BlueSphereController>();
        if (blue != null && !bluePlayers.ContainsKey(blue))
        {
            bluePlayers.Add(blue, new OriginalSettings
            {
                speed = blue.playerSpeed,
                jump = blue.jumpHeight,
                slipperiness = blue.slipperiness,
                rb = blue.GetComponent<Rigidbody>(),
                lastX = blue.transform.position.x
            });

            blue.playerSpeed *= speedMultiplier;
            blue.jumpHeight *= jumpMultiplier;
            blue.slipperiness = targetSlipperiness;
        }

        // 2. Вход КРАСНОГО шарика
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && !redPlayers.ContainsKey(red))
        {
            redPlayers.Add(red, new OriginalSettings
            {
                speed = red.playerSpeed,
                jump = red.jumpHeight,
                slipperiness = red.slipperiness,
                rb = red.GetComponent<Rigidbody>(),
                lastX = red.transform.position.x
            });

            red.playerSpeed *= speedMultiplier;
            red.jumpHeight *= jumpMultiplier;
            red.slipperiness = targetSlipperiness;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Выход СИНЕГО шарика
        BlueSphereController blue = other.GetComponent<BlueSphereController>();
        if (blue != null && bluePlayers.ContainsKey(blue))
        {
            OriginalSettings original = bluePlayers[blue];
            blue.playerSpeed = original.speed;
            blue.jumpHeight = original.jump;
            blue.slipperiness = original.slipperiness;
            bluePlayers.Remove(blue);
        }

        // Выход КРАСНОГО шарика
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && redPlayers.ContainsKey(red))
        {
            OriginalSettings original = redPlayers[red];
            red.playerSpeed = original.speed;
            red.jumpHeight = original.jump;
            red.slipperiness = original.slipperiness;
            redPlayers.Remove(red);
        }

        UpdateMovementSound();
    }

    private void UpdateMovementSound()
    {
        if (SubstanceSoundSource == null || SubstanceSoundClip == null) return;

        bool isAnyPlayerMovingX = false;

        // Проверяем всех синих игроков внутри триггера
        foreach (var pair in bluePlayers)
        {
            if (pair.Key == null) continue;
            if (IsMovingOnX(pair.Key.transform, pair.Value))
            {
                isAnyPlayerMovingX = true;
            }
        }

        // Проверяем всех красных игроков внутри триггера
        foreach (var pair in redPlayers)
        {
            if (pair.Key == null) continue;
            if (IsMovingOnX(pair.Key.transform, pair.Value))
            {
                isAnyPlayerMovingX = true;
            }
        }

        // Управляем воспроизведением звука
        if (isAnyPlayerMovingX)
        {
            if (!SubstanceSoundSource.isPlaying)
            {
                SubstanceSoundSource.clip = SubstanceSoundClip;
                SubstanceSoundSource.Play();
            }
        }
        else
        {
            if (SubstanceSoundSource.isPlaying)
            {
                SubstanceSoundSource.Stop();
            }
        }
    }

    private bool IsMovingOnX(Transform playerTransform, OriginalSettings data)
    {
        float currentX = playerTransform.position.x;
        float speedX = 0f;

        if (data.rb != null)
        {
            // Примечание: в Unity 6 используется linearVelocity. 
            // Если у тебя Unity 2022 или старше, замени linearVelocity на velocity.
            speedX = Mathf.Abs(data.rb.linearVelocity.x);
        }
        else if (Time.deltaTime > 0f)
        {
            // Запасной вариант, если движение идет через Transform без Rigidbody
            speedX = Mathf.Abs(currentX - data.lastX) / Time.deltaTime;
        }

        data.lastX = currentX;
        return speedX > minMoveThreshold;
    }
}
