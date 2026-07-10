using UnityEngine;

// Подключаем библиотеки Google Play только для Android-сборки
#if UNITY_ANDROID
using GooglePlayGames;
#endif

public class AchievementsManager : MonoBehaviour
{
    // Синглтон для быстрого доступа из любой точки игры
    public static AchievementsManager Instance { get; private set; }

    // Перечисление всех достижений в игре (наша база данных)
    public enum GameAchievement
    {
        FirstHandshake,   // Первая ачивка (рукопожатие)
        IconAchCat,       // Ачивка с котиком (meow)
        IconAchRainyDay,   // Ачивка "Дождливый день" (its_a_rainy_day)
        IconAchWatchYourStep,
        IconWrongPerson,
        IconKey,
        IconPortal,
        IconTheCardsAreShaken,
        IconTheEnd,
        IconTwelve,
        IconTwentyFour,
        IconThirtySix,
        IconFourtyEight,
        IconBeowulf, 
        IconBinaryLand,  
        IconBrrr,     
        IconCrowbar,   
        IconFilm,     
        IconFlower,   
        IconGlory,     
        IconHeaven,     
        IconSoClose,     
        IconStalker,     
        IconTree,         
        IconStar,         
        IconSphirror,      
        IconGems,           
        IconKnockKnock,      
        IconWorldRecord       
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
        Debug.Log("[AchievementsManager] Запущено на Android. Активация Google Play Services...");
        PlayGamesPlatform.Activate(); // Просто активируем платформу. Вход выполнит GooglePlayManager
#endif
    }

    // Единый метод для разблокировки достижений через внешние триггеры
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
        // ИСПРАВЛЕНО: Более надежная проверка статуса авторизации для v11+
        if (!PlayGamesPlatform.Instance.IsAuthenticated())
        {
            Debug.LogWarning("[AchievementsManager] Не удалось открыть ачивку: игрок не авторизован в Google Play.");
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
                return GPGSIds.achievement_meow;

            case GameAchievement.IconAchRainyDay:
                return GPGSIds.achievement_its_a_rainy_day;

            case GameAchievement.IconAchWatchYourStep:
                return GPGSIds.achievement_watch_your_step;

            case GameAchievement.IconWrongPerson:
                return GPGSIds.achievement_wrong_person;

            case GameAchievement.IconKey:
                return GPGSIds.achievement_key;

            case GameAchievement.IconPortal:
                return GPGSIds.achievement_portal;

            case GameAchievement.IconTheCardsAreShaken:
                return GPGSIds.achievement_the_cards_are_shaken;

            case GameAchievement.IconTheEnd:
                return GPGSIds.achievement_the_end;

            case GameAchievement.IconTwelve:
                return GPGSIds.achievement_next_more;

            case GameAchievement.IconTwentyFour:
                return GPGSIds.achievement_so_far_so_good;

            case GameAchievement.IconThirtySix:
                return GPGSIds.achievement_fifty_fifty;

            case GameAchievement.IconFourtyEight:
                return GPGSIds.achievement_purposeful;

            case GameAchievement.IconBeowulf:
                return GPGSIds.achievement_beowulf;

            case GameAchievement.IconBinaryLand:
                return GPGSIds.achievement_binary_land;

            case GameAchievement.IconBrrr:
                return GPGSIds.achievement_brrr;

            case GameAchievement.IconCrowbar:
                return GPGSIds.achievement_crowbar;

            case GameAchievement.IconFilm:
                return GPGSIds.achievement_epilogue;

            case GameAchievement.IconFlower:
                return GPGSIds.achievement_flower;

            case GameAchievement.IconGlory:
                return GPGSIds.achievement_glory;

            case GameAchievement.IconHeaven:
                return GPGSIds.achievement_heaven;

            case GameAchievement.IconSoClose:
                return GPGSIds.achievement_so_close;

            case GameAchievement.IconStalker:
                return GPGSIds.achievement_she_doesnt_let_go;

            case GameAchievement.IconTree:
                return GPGSIds.achievement_dead_valley;

            case GameAchievement.IconStar:
                return GPGSIds.achievement_astrologer;

            case GameAchievement.IconSphirror:
                return GPGSIds.achievement_sphirror;

            case GameAchievement.IconGems:
                return GPGSIds.achievement_jeweler;

            case GameAchievement.IconKnockKnock:
                return GPGSIds.achievement_knock_knock;

            case GameAchievement.IconWorldRecord:
                return GPGSIds.achievement_world_record;

            default:
                return string.Empty;
        }
    }
}
