using GooglePlayGames;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using UnityEngine;
using System.Text;

public class GooglePlayManager : MonoBehaviour
{
    private const string SaveName = "SphirrorRebirthSave";

    [Header("UI Elements")]
    public UnityEngine.UI.Image googlePlayButtonImage; // Ссылка на иконку кнопки геймпада

    void Awake()
    {
        // Инициализация в v11+ происходит автоматически
        PlayGamesPlatform.DebugLogEnabled = true;
        PlayGamesPlatform.Activate();
    }

    void Start()
    {
        // Автоматически пытаемся войти при старте игры
        SignInToGooglePlay();
    }

    private void SignInToGooglePlay()
    {
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
    }

    // МЕТОД ОБРАБОТКИ ВХОДА
    private void ProcessAuthentication(SignInStatus status)
    {
        if (status == SignInStatus.Success)
        {
            Debug.Log("[GooglePlay] Успешный вход в Google Play Games!");

            // Если вход успешен: красим в зеленый и делаем полностью видимым (Альфа = 1.0)
            if (googlePlayButtonImage != null)
            {
                googlePlayButtonImage.color = new Color(0f, 1f, 0f, 1.0f); // Зеленый, непрозрачный
            }

            LoadGameFromCloud();
        }
        else
        {
            Debug.LogError("[GooglePlay] Ошибка входа, статус: " + status);

            // Если войти не удалось: красим в белый и делаем полупрозрачным (Альфа = 0.4)
            if (googlePlayButtonImage != null)
            {
                googlePlayButtonImage.color = new Color(1f, 1f, 1f, 0.4f); // Белый, прозрачность 40%
            }
        }
    }

    // ==========================================
    // ФУНКЦИЯ СОХРАНЕНИЯ В ОБЛАКО
    // ==========================================
    public void SaveGameToCloud(string jsonData)
    {
        // Проверка интернета
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Debug.LogWarning("[GooglePlay] Нет подключения к интернету. Сохранение отменено.");
            return;
        }

        // Проверка авторизации
        if (!PlayGamesPlatform.Instance.IsAuthenticated())
        {
            Debug.LogWarning("[GooglePlay] Игрок не авторизован. Сохранение отменено.");
            return;
        }

        byte[] dataToSave = Encoding.UTF8.GetBytes(jsonData);
        ISavedGameClient savedGameClient = PlayGamesPlatform.Instance.SavedGame;

        savedGameClient.OpenWithAutomaticConflictResolution(
            SaveName,
            DataSource.ReadCacheOrNetwork,
            ConflictResolutionStrategy.UseLongestPlaytime,
            (status, game) => {
                if (status == SavedGameRequestStatus.Success)
                {
                    SavedGameMetadataUpdate updatedMetadata = new SavedGameMetadataUpdate.Builder()
                        .WithUpdatedDescription("Sphirror:Rebirth Автосохранение")
                        .Build();

                    savedGameClient.CommitUpdate(game, updatedMetadata, dataToSave, (writeStatus, writeGame) => {
                        if (writeStatus == SavedGameRequestStatus.Success)
                        {
                            Debug.Log("[GooglePlay] Данные успешно отправлены в облако!");
                        }
                    });
                }
                else
                {
                    Debug.LogError("[GooglePlay] Ошибка открытия слота сохранения: " + status);
                }
            }
        );
    }

    // ==========================================
    // ФУНКЦИЯ ЗАГРУЗКИ ИЗ ОБЛАКА
    // ==========================================
    public void LoadGameFromCloud()
    {
        if (!PlayGamesPlatform.Instance.IsAuthenticated()) return;

        ISavedGameClient savedGameClient = PlayGamesPlatform.Instance.SavedGame;

        savedGameClient.OpenWithAutomaticConflictResolution(
            SaveName,
            DataSource.ReadCacheOrNetwork,
            ConflictResolutionStrategy.UseLongestPlaytime,
            (status, game) => {
                if (status == SavedGameRequestStatus.Success)
                {
                    savedGameClient.ReadBinaryData(game, (readStatus, data) => {
                        if (readStatus == SavedGameRequestStatus.Success)
                        {
                            string loadedJson = Encoding.UTF8.GetString(data);
                            Debug.Log("[GooglePlay] Данные успешно скачаны: " + loadedJson);

                            if (!string.IsNullOrEmpty(loadedJson))
                            {
                                // Запишите данные в ваш локальный ключ PlayerPrefs
                                PlayerPrefs.SetString("SaveKey", loadedJson);
                                PlayerPrefs.Save();

                                // ТУТ МОЖНО: Вызвать метод обновления меню вашей игры
                            }
                        }
                    });
                }
            }
        );
    }

    // ==========================================
    // МЕТОДЫ ДЛЯ КНОПКИ В МЕНЮ НАСТРОЕК
    // ==========================================
    public bool IsPlayerLoggedIn()
    {
        return PlayGamesPlatform.Instance.IsAuthenticated();
    }

    public void ToggleGooglePlayConnection()
    {
        if (IsPlayerLoggedIn())
        {
            // Ручной выход SignOut больше не поддерживается Google внутри приложений в v11+
            Debug.Log("[GooglePlay] Игрок уже авторизован в системе.");
        }
        else
        {
            SignInToGooglePlay();
        }
    }
}
