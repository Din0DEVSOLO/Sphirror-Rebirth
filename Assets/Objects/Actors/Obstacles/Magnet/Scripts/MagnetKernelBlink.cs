using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MagnetKernelBlink : MonoBehaviour
{
    private Material mat;
    private Color baseColor;
    private AudioSource audioSource;

    [Header("Звук магнита")]
    [Tooltip("Аудиоклип, который будет играть по кругу, пока цель в триггере")]
    public AudioClip magnetSound;

    // Настройки спокойного оранжевого мигания
    private float speed = 0.8f;
    private Color glowColor = new Color(1f, 0.2190538f, 0f); // Насыщенный оранжевый
    private float intensity = 0.5f;

    // Настройки частого ярко-красного мигания при срабатывании
    private float activeRedSpeed = 3.5f; // В ~4.5 раза чаще оранжевого
    private Color activeRedColor = new Color(1f, 0.02f, 0.02f); // Ярко-красный
    private float activeRedIntensity = 5f; // Пиковая яркость свечения

    // Список объектов с нужными тегами внутри триггера
    private HashSet<Collider> targetsInTrigger = new HashSet<Collider>();

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = true;

        Renderer rend = GetComponentInChildren<Renderer>();

        if (rend != null)
        {
            mat = rend.material;
            baseColor = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : mat.color;

            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
    }

    private void LateUpdate()
    {
        if (mat == null) return;

        // Очищаем список от удаленных или выключенных объектов
        targetsInTrigger.RemoveWhere(c => c == null || !c.gameObject.activeInHierarchy);

        if (targetsInTrigger.Count > 0)
        {
            // Кто-то из нужных тегов в триггере: часто и интенсивно мигаем красным
            float fastWave = Mathf.PingPong(Time.time * activeRedSpeed, 1f);

            // Пульсируем от 35% до 100% яркости, чтобы ядро всегда оставалось явно красным
            float pulse = Mathf.Lerp(0.35f, 1f, fastWave);

            mat.SetColor("_EmissionColor", activeRedColor * (pulse * activeRedIntensity));
            SetMainColor(activeRedColor * pulse);

            // Запускаем зацикленный звук
            if (audioSource != null && magnetSound != null && !audioSource.isPlaying)
            {
                audioSource.clip = magnetSound;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
        else
        {
            // Никого нет: плавно и медленно мигаем оранжевым цветом
            float wave = Mathf.PingPong(Time.time * speed, 1f);
            mat.SetColor("_EmissionColor", glowColor * (wave * intensity));

            Color tintedColor = Color.Lerp(baseColor, glowColor, wave * 0.4f);
            SetMainColor(tintedColor);

            // Останавливаем звук
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Blue Sphere") || other.CompareTag("Red Sphere"))
        {
            targetsInTrigger.Add(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Blue Sphere") || other.CompareTag("Red Sphere"))
        {
            targetsInTrigger.Remove(other);
        }
    }

    private void SetMainColor(Color color)
    {
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", color);
        else
            mat.color = color;
    }
}
