using UnityEngine;

public class PortalTeleport : MonoBehaviour
{
    private CharacterController controller;
    private AudioSource PortalSoundSource;

    [SerializeField] AudioClip PortalSoundClip;
    [SerializeField] AudioClip WrongPortalClip;

    [SerializeField] private GameObject[] AllowedPortal;   // if Blue Portal for Blue Sphere or Red Portal for Red Sphere
    [SerializeField] private GameObject[] WrongPortal;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        PortalSoundSource = GetComponent<AudioSource>();
        if (PortalSoundSource == null)
        {
            PortalSoundSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        for (int i = 0; i < AllowedPortal.Length; i++)
        {
            if (hit.gameObject == AllowedPortal[i])
            {
                TeleportPoint tp = hit.gameObject.GetComponent<TeleportPoint>();
                if (tp != null)
                {
                    PortalSoundSource.clip = PortalSoundClip;
                    PortalSoundSource.Play();
                    transform.position = tp.destination.position;

                    // ====================================================================
                    // НАЧАЛО БЛОКА АЧИВКИ С ПОРТАЛОМ:
                    Debug.Log("[PortalTeleport] Сфера успешно вошла в правильный портал! Проверяем ачивку...");

                    // Проверяем, разблокирована ли ачивка портала ранее
                    if (PlayerPrefs.GetInt("PortalAchievementUnlocked", 0) == 0)
                    {
                        if (AchievementsManager.Instance != null)
                        {
                            // Вызываем разблокировку ачивки Портала из нашего enum
                            AchievementsManager.Instance.Unlock(AchievementsManager.GameAchievement.IconPortal);

                            // Сохраняем флаг в память устройства, чтобы исключить повторные вызовы
                            PlayerPrefs.SetInt("PortalAchievementUnlocked", 1);
                            PlayerPrefs.Save();
                        }
                        else
                        {
                            Debug.LogError("[PortalTeleport] AchievementsManager не найден на сцене!");
                        }
                    }
                    // КОНЕЦ БЛОКА АЧИВКИ
                    // ====================================================================
                }
            }
        }

        for (int i = 0; i < WrongPortal.Length; i++)
        {
            if (hit.gameObject == WrongPortal[i])
            {
                TeleportPoint tp = hit.gameObject.GetComponent<TeleportPoint>();
                if (tp != null)
                {
                    PortalSoundSource.clip = WrongPortalClip;
                    PortalSoundSource.Play();
                }
            }
        }
    }
}
