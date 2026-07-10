using UnityEngine;
using UnityEngine.InputSystem.XR;

public class MovableMonolith : MonoBehaviour
{
    private AudioSource MonolithSound;
    private Animator animator;

    [SerializeField] AudioClip GongClip;
    [SerializeField] AudioClip ClosedClip;
    [SerializeField] AudioClip OpenClip;
    [SerializeField] AudioClip PuzzleCompleteClip;
    [SerializeField] Light GemLight;

    private string GempPurple = "Gem Purple";

    private void Awake()
    {
        animator = GetComponent<Animator>();

        MonolithSound = GetComponent<AudioSource>();
        if (MonolithSound == null)
        {
            MonolithSound = gameObject.AddComponent<AudioSource>();
        }
    }

    private void Start()
    {
        if (PlayerPrefs.HasKey(GempPurple))
        {
            GemLight.enabled = true;

            MonolithSound.clip = PuzzleCompleteClip;
            MonolithSound.Play();
        }
        else GemLight.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Blue Sphere"))
        {
            if (PlayerPrefs.HasKey(GempPurple))
            {
                animator.SetBool("Monolith Moving", true);
                MonolithSound.clip = GongClip;
                MonolithSound.Play();
                GemLight.enabled = false;

                // ИСПРАВЛЕНО: Триггерим достижение IconKnockKnock через синглтон
                if (AchievementsManager.Instance != null)
                {
                    AchievementsManager.Instance.Unlock(AchievementsManager.GameAchievement.IconKnockKnock);
                }
                else
                {
                    Debug.LogError("[MovableMonolith] Ошибка! AchievementsManager не найден. Убедитесь, что объект с ним создан при старте игры.");
                }

            }
            else
            {
                // Выполняется, если ключа GempPurple еще нет в PlayerPrefs
                MonolithSound.clip = ClosedClip;
                MonolithSound.Play();

                // ИСПРАВЛЕНО: Лог перенаправлен на ачивку IconKnockKnock
                Debug.Log("[MovableMonolith] Сфера вошла в триггер, но ключ 'Gem Purple' отсутствует. Отправляем запрос на ачивку: IconKnockKnock");

                // ИСПРАВЛЕНО: Триггерим достижение IconKnockKnock через синглтон
                if (AchievementsManager.Instance != null)
                {
                    AchievementsManager.Instance.Unlock(AchievementsManager.GameAchievement.IconKnockKnock);
                }
                else
                {
                    Debug.LogError("[MovableMonolith] Ошибка! AchievementsManager не найден. Убедитесь, что объект с ним создан при старте игры.");
                }
            }
        }
    }
}
