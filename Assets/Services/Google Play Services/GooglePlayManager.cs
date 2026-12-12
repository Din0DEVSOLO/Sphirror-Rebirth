using UnityEngine;
using System.Text;

#if UNITY_ANDROID
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
#endif

public class GooglePlayManager : MonoBehaviour
{
    // Меняем имя файла в облаке! 
    // Старый файл "SphirrorRebirthSave" с 60 уровнями останется в прошлом 
    // и никогда не перезапишет новую версию на 20 уровней.
    private const string SaveName = "SphirrorRebirthSave_v2";

    void Awake()
    {
#if UNITY_ANDROID
        PlayGamesPlatform.DebugLogEnabled = true;
        PlayGamesPlatform.Activate();
#endif
    }

    public void SignInToGooglePlay()
    {
#if UNITY_ANDROID
        Debug.Log("[GooglePlay] Попытка авторизации в Google Play Игры...");
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
#endif
    }

#if UNITY_ANDROID
    private void ProcessAuthentication(SignInStatus status)
    {
        if (status == SignInStatus.Success)
        {
            Debug.Log("[GooglePlay] Успешный вход в Google Play Games!");
            LoadGameFromCloud();
        }
        else
        {
            Debug.LogError("[GooglePlay] Ошибка входа, статус: " + status);
        }
    }
#endif

    public bool IsPlayerLoggedIn()
    {
#if UNITY_ANDROID
        return PlayGamesPlatform.Instance.IsAuthenticated();
#else
        return false;
#endif
    }

    // ==========================================
    // ФУНКЦИИ ОБЛАКА
    // ==========================================
    public void SaveGameToCloud(string jsonData)
    {
        if (Application.internetReachability == NetworkReachability.NotReachable || !IsPlayerLoggedIn()) return;

#if UNITY_ANDROID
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
                        .WithUpdatedDescription("Sphirror:Rebirth Автосохранение (v2)")
                        .Build();

                    savedGameClient.CommitUpdate(game, updatedMetadata, dataToSave, (writeStatus, writeGame) => {
                        if (writeStatus == SavedGameRequestStatus.Success)
                        {
                            Debug.Log("[GooglePlay] Данные успешно отправлены в облако!");
                        }
                    });
                }
            }
        );
#endif
    }

    public void LoadGameFromCloud()
    {
        if (!IsPlayerLoggedIn()) return;

#if UNITY_ANDROID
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
                            if (!string.IsNullOrEmpty(loadedJson))
                            {
                                PlayerPrefs.SetString("SaveKey", loadedJson);
                                PlayerPrefs.SetInt(SaveMigrationManager.SAVE_VERSION_KEY, SaveMigrationManager.CURRENT_SAVE_VERSION);
                                PlayerPrefs.Save();
                                Debug.Log("[GooglePlay] Сохранение успешно загружено из облака и записано в PlayerPrefs!");
                            }
                        }
                    });
                }
            }
        );
#endif
    }
}





//OLD
/*using UnityEngine;
using System.Text;

// Директивы для плагина Google Play Games (активны только на Android)
#if UNITY_ANDROID
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
#endif

public class GooglePlayManager : MonoBehaviour
{
    private const string SaveName = "SphirrorRebirthSave";

    void Awake()
    {
#if UNITY_ANDROID
        PlayGamesPlatform.DebugLogEnabled = true;
        PlayGamesPlatform.Activate();
#endif
    }

    public void SignInToGooglePlay()
    {
#if UNITY_ANDROID
        Debug.Log("[GooglePlay] Попытка авторизации в Google Play Игры...");
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
#endif
    }

#if UNITY_ANDROID
    private void ProcessAuthentication(SignInStatus status)
    {
        if (status == SignInStatus.Success)
        {
            Debug.Log("[GooglePlay] Успешный вход в Google Play Games!");
            LoadGameFromCloud();
        }
        else
        {
            Debug.LogError("[GooglePlay] Ошибка входа, статус: " + status);
        }
    }
#endif

    public bool IsPlayerLoggedIn()
    {
#if UNITY_ANDROID
        return PlayGamesPlatform.Instance.IsAuthenticated();
#else
 return false;
#endif
    }

    // ==========================================
    // ФУНКЦИИ ОБЛАКА
    // ==========================================
    public void SaveGameToCloud(string jsonData)
    {
        if (Application.internetReachability == NetworkReachability.NotReachable || !IsPlayerLoggedIn()) return;

#if UNITY_ANDROID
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
        }
        );
#endif
    }

    public void LoadGameFromCloud()
    {
        if (!IsPlayerLoggedIn()) return;

#if UNITY_ANDROID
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
                        if (!string.IsNullOrEmpty(loadedJson))
                        {
                            PlayerPrefs.SetString("SaveKey", loadedJson);
                            PlayerPrefs.Save();
                            Debug.Log("[GooglePlay] Сохранение успешно загружено из облака и записано в PlayerPrefs!");
                        }
                    }
                });
            }
        }
        );
#endif
    }
}*/










