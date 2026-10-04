using System.Collections.Generic;
using UnityEngine;

public class SurfaceProperties : MonoBehaviour
{
    [Tooltip("Speed multiplier (e.g., 0.4 for mud, 1.5 for boost pad)")]
    [SerializeField] private float speedMultiplier = 1f;

    [Tooltip("Jump multiplier (e.g., 2.5 for trampoline, 0 to disable jumping)")]
    [SerializeField] private float jumpMultiplier = 1f;

    [Tooltip("Gravity multiplier (e.g., 0.5 for low gravity zone)")]
    [SerializeField] private float gravityMultiplier = 1f;

    [Tooltip("Slipperiness level of the zone (1 = regular floor, 0.1 = very slippery ice)")]
    [Range(0.01f, 1f)][SerializeField] private float targetSlipperiness = 1f;

    // Dictionaries to store the original settings of entered characters (Blue and Red)
    private Dictionary<BlueSphereController, OriginalSettings> bluePlayers = new Dictionary<BlueSphereController, OriginalSettings>();
    private Dictionary<RedSphereController, OriginalSettings> redPlayers = new Dictionary<RedSphereController, OriginalSettings>();

    // Structure to save default "factory" settings
    private struct OriginalSettings
    {
        public float speed;
        public float jump;
        public float gravity;
        public float slipperiness;
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. Check if the BLUE sphere entered
        BlueSphereController blue = other.GetComponent<BlueSphereController>();
        if (blue != null && !bluePlayers.ContainsKey(blue))
        {
            // Save the base settings of the blue sphere
            bluePlayers.Add(blue, new OriginalSettings
            {
                speed = blue.playerSpeed,
                jump = blue.jumpHeight,
                gravity = blue.gravityValue,
                slipperiness = blue.slipperiness
            });

            // Apply this surface's modifiers to the blue sphere
            blue.playerSpeed *= speedMultiplier;
            blue.jumpHeight *= jumpMultiplier;
            blue.gravityValue *= gravityMultiplier;
            blue.slipperiness = targetSlipperiness; // Assign slipperiness directly
        }

        // 2. Check if the RED sphere entered
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && !redPlayers.ContainsKey(red))
        {
            // Save the base settings of the red sphere
            redPlayers.Add(red, new OriginalSettings
            {
                speed = red.playerSpeed,
                jump = red.jumpHeight,
                gravity = red.gravityValue,
                slipperiness = red.slipperiness
            });

            // Apply this surface's modifiers to the red sphere
            red.playerSpeed *= speedMultiplier;
            red.jumpHeight *= jumpMultiplier;
            red.gravityValue *= gravityMultiplier;
            red.slipperiness = targetSlipperiness;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Restore original settings to the BLUE sphere upon exiting
        BlueSphereController blue = other.GetComponent<BlueSphereController>();
        if (blue != null && bluePlayers.ContainsKey(blue))
        {
            OriginalSettings original = bluePlayers[blue];
            blue.playerSpeed = original.speed;
            blue.jumpHeight = original.jump;
            blue.gravityValue = original.gravity;
            blue.slipperiness = original.slipperiness;

            bluePlayers.Remove(blue); // Remove from tracking list
        }

        // Restore original settings to the RED sphere upon exiting
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && redPlayers.ContainsKey(red))
        {
            OriginalSettings original = redPlayers[red];
            red.playerSpeed = original.speed;
            red.jumpHeight = original.jump;
            red.gravityValue = original.gravity;
            red.slipperiness = original.slipperiness;

            redPlayers.Remove(red); // Remove from tracking list
        }
    }
}


