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



    // Dictionaries to store the original settings of entered characters (Blue and Red)
    private Dictionary<BlueSphereController, OriginalSettings> bluePlayers = new Dictionary<BlueSphereController, OriginalSettings>();
    private Dictionary<RedSphereController, OriginalSettings> redPlayers = new Dictionary<RedSphereController, OriginalSettings>();

    // Structure to save default "factory" settings
    private struct OriginalSettings
    {
        public float speed;
        public float jump;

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
            });

            // Apply this surface's modifiers to the blue sphere
            blue.playerSpeed *= speedMultiplier;
            blue.jumpHeight *= jumpMultiplier;
            blue.slipperiness = targetSlipperiness;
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
            });

            // Apply this surface's modifiers to the red sphere
            red.playerSpeed *= speedMultiplier;
            red.jumpHeight *= jumpMultiplier;
            red.slipperiness = targetSlipperiness;
        }

        SubstanceSoundSource.clip = SubstanceSoundClip;
        SubstanceSoundSource.Play();

    }

    private void OnTriggerExit(Collider other)
    {
        // Restore original settings to the BLUE sphere upon exiting
        BlueSphereController blue = other.GetComponent<BlueSphereController>(); // Note: Kept your type structure
        if (blue != null && bluePlayers.ContainsKey(blue))
        {
            OriginalSettings original = bluePlayers[blue];
            blue.playerSpeed = original.speed;
            blue.jumpHeight = original.jump;
            blue.slipperiness = targetSlipperiness;
            bluePlayers.Remove(blue); // Remove from tracking list
        }

        // Restore original settings to the RED sphere upon exiting
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && redPlayers.ContainsKey(red))
        {
            OriginalSettings original = redPlayers[red];
            red.playerSpeed = original.speed;
            red.jumpHeight = original.jump;
            red.slipperiness = targetSlipperiness;

            redPlayers.Remove(red); // Remove from tracking list
        }
    }
}

