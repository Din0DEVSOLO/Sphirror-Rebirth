using GooglePlayGames;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame; // Пространство имен для работы с облаком
using UnityEngine;
using System.Text;

public class GooglePlayManager : MonoBehaviour
{
    private const string SaveName = "SphirrorRebirthSave";

    void Awake()
    {
        // В v11+ инициализация происходит автоматически при старте игры!
        // Логи включаются теперь одной простой командой:
        PlayGamesPlatform.DebugLogEnabled = true;
        PlayGamesPlatform.Activate();
    }

    void Start()
    {
        // Запускаем авторизацию
        SignInToGooglePlay();
    }

    private void SignInToGooglePlay()
    {
        // В v11+ используется современный метод Authenticate
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
    }

    private void ProcessAuthentication(SignInStatus status)
    {
        if (status == SignInStatus.Success)
        {
            Debug.Log("[GooglePlay] Успешный вход в Google Play Games!");
            // Здесь в будущем можно автоматически вызывать загрузку сохранения LoadGameFromCloud();
        }
        else
        {
            Debug.LogError("[GooglePlay] Ошибка входа, статус: " + status);
        }
    }

    // ==========================================
    // ФУНКЦИЯ СОХРАНЕНИЯ В ОБЛАКО
    // ==========================================
    public void SaveGameToCloud(string jsonData)
    {
        // Проверяем, есть ли у устройства вообще доступ к сети
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Debug.LogWarning("[GooglePlay] Нет подключения к интернету. Сохранение отменено.");
            // ТУТ МОЖНО: Сохранить данные локально через PlayerPrefs, чтобы не потерять прогресс
            return;
        }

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

                            // ТОДО: Передайте строку loadedJson в ваш менеджер сохранений
                            // Пример: PlayerPrefs.SetString("SaveKey", loadedJson);
                        }
                    });
                }
            }
        );
    }
}
