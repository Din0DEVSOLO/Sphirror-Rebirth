using System.Collections.Generic;
using UnityEngine;

public class SubstancesScript : MonoBehaviour
{
    [SerializeField] private float speedMultiplier = 1f;
    [SerializeField] private float jumpMultiplier = 1f;
    [Range(0.01f, 1f)][SerializeField] private float targetSlipperiness = 1f;

    private AudioSource SubstanceSoundSource;
    [SerializeField] private AudioClip SubstanceSoundClip;

    private void Awake()
    {
        SubstanceSoundSource = GetComponent<AudioSource>();
        if (SubstanceSoundSource == null)
        {
            SubstanceSoundSource = gameObject.AddComponent<AudioSource>();
        }

        // Настраиваем AudioSource на зацикленный режим без автостарта
        SubstanceSoundSource.playOnAwake = false;
        SubstanceSoundSource.loop = true;
    }

    // Dictionaries to store the original settings of entered characters (Blue and Red)
    private Dictionary<BlueSphereController, OriginalSettings> bluePlayers = new Dictionary<BlueSphereController, OriginalSettings>();
    private Dictionary<RedSphereController, OriginalSettings> redPlayers = new Dictionary<RedSphereController, OriginalSettings>();

    // Structure to save default "factory" settings
    private struct OriginalSettings
    {
        public float speed;
        public float jump;
        public float slipperiness;
    }

    private void Update()
    {
        // На случай, если объект игрока был удален/выключен прямо внутри триггера
        CheckAndStopSoundIfEmpty();
    }

    private void OnTriggerEnter(Collider other)
    {
        bool playerEntered = false;

        // 1. Check if the BLUE sphere entered
        BlueSphereController blue = other.GetComponent<BlueSphereController>();
        if (blue != null && !bluePlayers.ContainsKey(blue))
        {
            bluePlayers.Add(blue, new OriginalSettings
            {
                speed = blue.playerSpeed,
                jump = blue.jumpHeight,
                slipperiness = blue.slipperiness
            });

            blue.playerSpeed *= speedMultiplier;
            blue.jumpHeight *= jumpMultiplier;
            blue.slipperiness = targetSlipperiness;
            playerEntered = true;
        }

        // 2. Check if the RED sphere entered
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && !redPlayers.ContainsKey(red))
        {
            redPlayers.Add(red, new OriginalSettings
            {
                speed = red.playerSpeed,
                jump = red.jumpHeight,
                slipperiness = red.slipperiness
            });

            red.playerSpeed *= speedMultiplier;
            red.jumpHeight *= jumpMultiplier;
            red.slipperiness = targetSlipperiness;
            playerEntered = true;
        }

        // Запускаем зацикленный звук, если вошел игрок и звук еще не играет
        if (playerEntered && SubstanceSoundClip != null && !SubstanceSoundSource.isPlaying)
        {
            SubstanceSoundSource.clip = SubstanceSoundClip;
            SubstanceSoundSource.loop = true;
            SubstanceSoundSource.Play();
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
            blue.slipperiness = original.slipperiness;
            bluePlayers.Remove(blue);
        }

        // Restore original settings to the RED sphere upon exiting
        RedSphereController red = other.GetComponent<RedSphereController>();
        if (red != null && redPlayers.ContainsKey(red))
        {
            OriginalSettings original = redPlayers[red];
            red.playerSpeed = original.speed;
            red.jumpHeight = original.jump;
            red.slipperiness = original.slipperiness;
            redPlayers.Remove(red);
        }

        // Останавливаем звук, если внутри не осталось ни одного игрока
        CheckAndStopSoundIfEmpty();
    }

    private void CheckAndStopSoundIfEmpty()
    {
        if (bluePlayers.Count == 0 && redPlayers.Count == 0)
        {
            if (SubstanceSoundSource != null && SubstanceSoundSource.isPlaying)
            {
                SubstanceSoundSource.Stop();
            }
        }
    }
}
