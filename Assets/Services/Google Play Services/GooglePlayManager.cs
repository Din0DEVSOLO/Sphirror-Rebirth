using GooglePlayGames; // Исправлено: добавлена буква 'u'
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using UnityEngine;
using System.Text;
using System.Collections;

public class GooglePlayManager : MonoBehaviour
{
    private const string SaveName = "SphirrorRebirthSave";

    [Header("UI Elements")]
    public UnityEngine.UI.Image googlePlayButtonImage; // Ссылка на иконку кнопки геймпада
    public GameObject errorPanel;                     // Элемент иерархии (Image с текстом ошибки)

    [Header("Settings")]
    [Tooltip("Время отображения панели ошибки в секундах")]
    public int errorDisplayTime = 3; // Исправлено: изменен на public, чтобы настраивать в инспекторе

    private Coroutine errorCoroutine;

    void Awake()
    {
        PlayGamesPlatform.DebugLogEnabled = true;
        PlayGamesPlatform.Activate();
    }

    void Start()
    {
        if (errorPanel != null)
        {
            errorPanel.SetActive(false);
        }

        UpdateUiState(IsPlayerLoggedIn());
    }

    private void SignInToGooglePlay()
    {
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
    }

    private void ProcessAuthentication(SignInStatus status)
    {
        if (status == SignInStatus.Success)
        {
            Debug.Log("[GooglePlay] Успешный вход в Google Play Games!");
            UpdateUiState(true);
            LoadGameFromCloud();
        }
        else
        {
            Debug.LogError("[GooglePlay] Ошибка входа, статус: " + status);
            UpdateUiState(false);
            ShowErrorWindow();
        }
    }

    private void UpdateUiState(bool isLoggedIn)
    {
        if (googlePlayButtonImage == null) return;

        if (isLoggedIn)
        {
            googlePlayButtonImage.color = new Color(0f, 1f, 0f, 1.0f); // Зеленый, непрозрачный
        }
        else
        {
            googlePlayButtonImage.color = new Color(1f, 1f, 1f, 0.4f); // Белый, полупрозрачный
        }
    }

    private void ShowErrorWindow()
    {
        if (errorPanel != null)
        {
            if (errorCoroutine != null)
            {
                StopCoroutine(errorCoroutine);
            }
            errorCoroutine = StartCoroutine(ErrorTimerRoutine());
        }
    }

    private IEnumerator ErrorTimerRoutine()
    {
        errorPanel.SetActive(true);
        yield return new WaitForSeconds(errorDisplayTime);
        errorPanel.SetActive(false);
    }

    // ==========================================
    // КНОПКА В МЕНЮ НАСТРОЕК
    // ==========================================
    public bool IsPlayerLoggedIn()
    {
        return PlayGamesPlatform.Instance.IsAuthenticated();
    }

    public void ToggleGooglePlayConnection()
    {
        // Исправлено: удалены лишние фигурные скобки
        if (IsPlayerLoggedIn())
        {
            Debug.Log("[GooglePlay] Перенаправление в приложение Google Play Игры...");

#if UNITY_ANDROID && !UNITY_EDITOR
            // Открывает официальное приложение "Google Play Игры" прямо на смартфоне
            Application.OpenURL("market://details?id=com.google.android.play.games");
#else
            // Если вы тестируете в редакторе Unity на ПК, откроется браузерная ссылка
            Application.OpenURL("https://google.com");
#endif
        }
        else
        {
            SignInToGooglePlay();
        }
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
