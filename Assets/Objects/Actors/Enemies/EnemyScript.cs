using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EnemyScript : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] GameObject[] waypoints;

    private int WaypointId = 0;
    private AudioSource source;

    [SerializeField] AudioClip fail;
    [SerializeField] GameObject Effect;
    [SerializeField] Transform Enemy;

    [SerializeField] private string SceneName;

    private void Start()
    {
        source = GetComponent<AudioSource>();
        if (source == null)
        {
            source = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter(Collider sphere)
    {
        if (sphere.CompareTag("Blue Sphere") || sphere.CompareTag("Red Sphere"))
        {
            // Выводим лог в консоль о столкновении с врагом
            Debug.Log($"[EnemyScript] Враг поймал объект '{sphere.name}'. Отправляем запрос на ачивку: IconWrongPerson");

            // Триггерим достижение "IconWrongPerson" через наш синглтон
            if (AchievementsManager.Instance != null)
            {
                AchievementsManager.Instance.Unlock(AchievementsManager.GameAchievement.IconWrongPerson);
            }
            else
            {
                Debug.LogError("[EnemyScript] Ошибка! AchievementsManager не найден. Убедитесь, что объект с ним создан при старте игры.");
            }

            // Уничтожаем сферу, которую поймал враг
            Destroy(sphere.gameObject);

            // Активируем эффект и запускаем корутину проигрыша
            Effect.SetActive(true);
            StartCoroutine(FailRoutine());
        }
    }

    private IEnumerator FailRoutine()
    {
        source.clip = fail;
        source.Play();

        // Ждем 1 секунду, пока проигрывается звук и горит эффект
        yield return new WaitForSeconds(1);

        // Перезагружаем сцену
        SceneManager.LoadScene(SceneName);
    }

    void EnemyMovement()
    {
        if (waypoints.Length != 0)
        {
            if (Vector3.Distance(waypoints[WaypointId].transform.position, transform.position) <= 0.05f) // Небольшая погрешность для точности
            {
                WaypointId++;
            }

            if (WaypointId >= waypoints.Length)
            {
                WaypointId = 0;
            }

            transform.position = Vector3.MoveTowards(transform.position, waypoints[WaypointId].transform.position, moveSpeed * Time.deltaTime);
        }
    }

    void Update()
    {
        EnemyMovement();
    }
}
