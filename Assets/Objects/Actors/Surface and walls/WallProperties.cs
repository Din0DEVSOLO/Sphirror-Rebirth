using System.Collections.Generic;
using UnityEngine;

public class WallTriggerProperties : MonoBehaviour
{
    public enum AxisToCheck { X, Y, XY }

    [Header("Wall Settings")]
    [Tooltip("Speed multiplier (e.g., 0 — the ball will stick completely to the wall, 2 — it will accelerate)")]
    [SerializeField] private float speedMultiplier = 1f;

    [Tooltip("Jump multiplier (e.g., 0 — disables jumping off the wall, 3 — allows a powerful bounce upward)")]
    [SerializeField] private float jumpMultiplier = 1f;

    [Tooltip("Gravity multiplier (e.g., 0 — disables gravity, preventing the ball from sliding down the wall)")]
    [SerializeField] private float gravityMultiplier = 1f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip wallSoundClip;
    [Tooltip("По какой оси отслеживать движение (X — горизонтально, Y — вертикально, XY — обе)")]
    [SerializeField] private AxisToCheck movementAxis = AxisToCheck.X;
    [Tooltip("Минимальная скорость, при которой включается звук")]
    [SerializeField] private float minMoveThreshold = 0.05f;

    private AudioSource wallSoundSource;

    private void Awake()
    {
        wallSoundSource = GetComponent<AudioSource>();
        if (wallSoundSource == null)
        {
            wallSoundSource = gameObject.AddComponent<AudioSource>();
        }

        wallSoundSource.playOnAwake = false;
        wallSoundSource.loop = true;
    }

    // Dictionaries to store the original settings of entered characters
    private Dictionary<BlueSphereController, OriginalSettings> bluePlayers = new Dictionary<BlueSphereController, OriginalSettings>();
    private Dictionary<RedSphereController, OriginalSettings> redPlayers = new Dictionary<RedSphereController, OriginalSettings>();

    private class OriginalSettings
    {
        public float speed;
        public float jump;
        public float gravity;
        public Rigidbody rb;
        public Vector3 lastPosition;
    }

    private void Update()
    {
        UpdateMovementSound();
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. Check the BLUE sphere
        BlueSphereController blue = other.GetComponent<BlueSphereController>();
        if (blue != null && !bluePlayers.ContainsKey(blue))
        {
            bluePlayers.Add(blue, new OriginalSettings
            {
                speed = blue.playerSpeed,
                jump = blue.jumpHeight,
                gravity = blue.gravityValue,
                rb = blue.GetComponent<Rigidbody>(),
                lastPosition = blue.transform.position
            });

            blue.playerSpeed *= speedMultiplier;
            blue.jumpHeight *= jumpMultiplier;
            blue.gravityValue *= gravityMultiplier;
        }

        // 2. Check the RED sphere
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && !redPlayers.ContainsKey(red))
        {
            redPlayers.Add(red, new OriginalSettings
            {
                speed = red.playerSpeed,
                jump = red.jumpHeight,
                gravity = red.gravityValue,
                rb = red.GetComponent<Rigidbody>(),
                lastPosition = red.transform.position
            });

            red.playerSpeed *= speedMultiplier;
            red.jumpHeight *= jumpMultiplier;
            red.gravityValue *= gravityMultiplier;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Restore settings to the BLUE sphere upon moving away from the wall
        BlueSphereController blue = other.GetComponent<BlueSphereController>();
        if (blue != null && bluePlayers.ContainsKey(blue))
        {
            OriginalSettings original = bluePlayers[blue];
            blue.playerSpeed = original.speed;
            blue.jumpHeight = original.jump;
            blue.gravityValue = original.gravity;

            bluePlayers.Remove(blue);
        }

        // Restore settings to the RED sphere upon moving away from the wall
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && redPlayers.ContainsKey(red))
        {
            OriginalSettings original = redPlayers[red];
            red.playerSpeed = original.speed;
            red.jumpHeight = original.jump;
            red.gravityValue = original.gravity;

            redPlayers.Remove(red);
        }

        UpdateMovementSound();
    }

    private void UpdateMovementSound()
    {
        if (wallSoundSource == null || wallSoundClip == null) return;

        bool isAnyPlayerMoving = false;

        foreach (var pair in bluePlayers)
        {
            if (pair.Key == null) continue;
            if (IsPlayerMoving(pair.Key.transform, pair.Value))
            {
                isAnyPlayerMoving = true;
            }
        }

        foreach (var pair in redPlayers)
        {
            if (pair.Key == null) continue;
            if (IsPlayerMoving(pair.Key.transform, pair.Value))
            {
                isAnyPlayerMoving = true;
            }
        }

        if (isAnyPlayerMoving)
        {
            if (!wallSoundSource.isPlaying)
            {
                wallSoundSource.clip = wallSoundClip;
                wallSoundSource.Play();
            }
        }
        else
        {
            if (wallSoundSource.isPlaying)
            {
                wallSoundSource.Stop();
            }
        }
    }

    private bool IsPlayerMoving(Transform playerTransform, OriginalSettings data)
    {
        Vector3 currentPos = playerTransform.position;
        Vector2 velocity2D = Vector2.zero;

        if (data.rb != null)
        {
            // Для Unity 6 используется linearVelocity. 
            // Если у тебя Unity 2022 или старше, замени linearVelocity на velocity.
            velocity2D = new Vector2(Mathf.Abs(data.rb.linearVelocity.x), Mathf.Abs(data.rb.linearVelocity.y));
        }
        else if (Time.deltaTime > 0f)
        {
            velocity2D = new Vector2(
                Mathf.Abs(currentPos.x - data.lastPosition.x) / Time.deltaTime,
                Mathf.Abs(currentPos.y - data.lastPosition.y) / Time.deltaTime
            );
        }

        data.lastPosition = currentPos;

        switch (movementAxis)
        {
            case AxisToCheck.X:
                return velocity2D.x > minMoveThreshold;
            case AxisToCheck.Y:
                return velocity2D.y > minMoveThreshold;
            case AxisToCheck.XY:
                return velocity2D.magnitude > minMoveThreshold;
            default:
                return false;
        }
    }
}
