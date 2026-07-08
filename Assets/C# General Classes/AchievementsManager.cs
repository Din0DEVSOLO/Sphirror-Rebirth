using UnityEngine;

// Подключаем библиотеки Google Play только для Android-сборки
#if UNITY_ANDROID
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#endif

public class AchievementsManager : MonoBehaviour
{
    // Синглтон для быстрого доступа из любой точки игры
    public static AchievementsManager Instance { get; private set; }

    // Перечисление всех достижений в игре
    public enum GameAchievement
    {
        FirstHandshake,   // Первая ачивка (рукопожатие)
        IconAchCat,       // Добавлено: ачивка с котиком (обычная)
        IconAchRainyDay   // Добавлено: ачивка "Дождливый день" (обычная)
    }

    private void Awake()
    {
        // Настройка синглтона
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Скрипт не уничтожится при перезагрузке сцен
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
#if UNITY_EDITOR
        Debug.Log("<color=#00FF00><b>[AchievementsManager]</b></color> Запущено в редакторе Unity. Включаем эмулятор.");
#elif UNITY_ANDROID
        Debug.Log("[AchievementsManager] Запущено на Android. Инициализация Google Play Services...");
        PlayGamesPlatform.Activate();
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
#endif
    }

#if UNITY_ANDROID
    private void ProcessAuthentication(SignInStatus status)
    {
        if (status == SignInStatus.Success)
        {
            Debug.Log("[AchievementsManager] Успешный вход в аккаунт Google Play!");
        }
        else
        {
            Debug.LogWarning($"[AchievementsManager] Ошибка авторизации. Статус: {status}");
        }
    }
#endif

    // Единый метод для разблокировки достижений
    public void Unlock(GameAchievement achievement)
    {
        string id = GetGooglePlayID(achievement);

#if UNITY_EDITOR
        // Этот код выполнится ТОЛЬКО в редакторе на ПК
        Debug.Log($"<color=#00FF00><b>[ЭМУЛЯТОР АЧИВОК]</b></color> Вызван метод разблокировки! " +
                  $"\n• Достижение: <b>{achievement}</b>" +
                  $"\n• Направлено в Google Play ID: <color=#FFA500><b>{id}</b></color>");
#elif UNITY_ANDROID
        // Этот код выполнится ТОЛЬКО на реальном телефоне
        if (!Social.localUser.authenticated)
        {
            Debug.LogWarning("[AchievementsManager] Не удалось открыть ачивку: игрок не авторизован.");
            return;
        }

        if (string.IsNullOrEmpty(id))
        {
            Debug.LogError($"[AchievementsManager] ID для ачивки {achievement} не настроен!");
            return;
        }

        // Отправляем запрос на сервера Google
        Social.ReportProgress(id, 100.0f, (bool success) => {
            if (success)
            {
                Debug.Log($"[AchievementsManager] Google Play одобрил! Ачивка {achievement} разблокирована.");
            }
            else
            {
                Debug.LogError($"[AchievementsManager] Сервер отклонил запрос для ачивки {achievement}");
            }
        });
#endif
    }

    // Метод, который связывает enum с реальным ID из Google Play Console
    private string GetGooglePlayID(GameAchievement achievement)
    {
        switch (achievement)
        {
            case GameAchievement.FirstHandshake:
                return GPGSIds.achievement_first_handshake;

            case GameAchievement.IconAchCat:
                // Сюда автоматически подставится сгенерированный ID после настройки в консоли.
                // Внимание: если плагин назовет константу иначе, просто подправьте имя после точки.
                return GPGSIds.achievement_meow;

            case GameAchievement.IconAchRainyDay:
                return GPGSIds.achievement_its_a_rainy_day;

            default:
                return string.Empty;
        }
    }
}
