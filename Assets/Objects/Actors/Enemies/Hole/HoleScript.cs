using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class HoleScript : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private string SceneName;

    [SerializeField] private ParticleSystem HoleParticle;

    private AudioSource HoleSound;

    private void Start()
    {
        HoleSound = GetComponent<AudioSource>();
        if (HoleSound == null)
        {
            HoleSound = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter(Collider sphere)
    {
        if (sphere.CompareTag("Blue Sphere") || sphere.CompareTag("Red Sphere"))
        {
            // Выводим лог о том, что сфера упала в яму
            Debug.Log($"[HoleScript] Объект '{sphere.name}' попал в яму. Отправляем запрос на ачивку: IconAchWatchYourStep");

            // Триггерим достижение "Смотри под ноги" через наш синглтон
            if (AchievementsManager.Instance != null)
            {
                AchievementsManager.Instance.Unlock(AchievementsManager.GameAchievement.IconAchWatchYourStep);
            }
            else
            {
                Debug.LogError("[HoleScript] Ошибка! AchievementsManager не найден. Убедитесь, что объект с ним создан при старте игры.");
            }

            if (HoleParticle != null)
            {
                HoleParticle.Play();
            }

            // Уничтожаем сферу, попавшую в яму
            Destroy(sphere.gameObject);

            // Запускаем звук и перезагрузку сцены с задержкой
            StartCoroutine(LoadSceneRoutine());
        }
    }

    private IEnumerator LoadSceneRoutine()
    {
        HoleSound.clip = clip;
        HoleSound.Play();

        // Ждем 1 секунду, пока проиграется звук
        yield return new WaitForSeconds(1f);

        // Загружаем сцену
        SceneManager.LoadScene(SceneName);
    }
}
