using System.Collections.Generic;
using UnityEngine;

public class WallTriggerProperties : MonoBehaviour
{
    [Tooltip("Speed multiplier (e.g., 0 — the ball will stick completely to the wall, 2 — it will accelerate)")]
    [SerializeField] private float speedMultiplier = 1f;

    [Tooltip("Jump multiplier (e.g., 0 — disables jumping off the wall, 3 — allows a powerful bounce upward)")]
    [SerializeField] private float jumpMultiplier = 1f;

    [Tooltip("Gravity multiplier (e.g., 0 — disables gravity, preventing the ball from sliding down the wall)")]
    [SerializeField] private float gravityMultiplier = 1f;

    // Dictionaries to store the original settings of entered characters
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
        // 1. Check the BLUE sphere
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

        // 2. Check the RED sphere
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
    }
}


