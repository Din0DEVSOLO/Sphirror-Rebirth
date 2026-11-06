using GooglePlayGames;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using UnityEngine;
using System.Text;

public class GooglePlayManager : MonoBehaviour
{
    private const string SaveName = "SphirrorRebirthSave";



     void Awake()
    {
        PlayGamesPlatform.DebugLogEnabled = true;
        PlayGamesPlatform.Activate();
    }

    
    public void SignInToGooglePlay()
    {
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
    }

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

    public bool IsPlayerLoggedIn()
    {
        return PlayGamesPlatform.Instance.IsAuthenticated();
    }

    // ==========================================
    // ФУНКЦИИ ОБЛАКА
    // ==========================================
    public void SaveGameToCloud(string jsonData)
    {
        if (Application.internetReachability == NetworkReachability.NotReachable || !IsPlayerLoggedIn()) return;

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
    }

    public void LoadGameFromCloud()
    {
        if (!IsPlayerLoggedIn()) return;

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
                            }
                        }
                    });
                }
            }
        );
    }
}
