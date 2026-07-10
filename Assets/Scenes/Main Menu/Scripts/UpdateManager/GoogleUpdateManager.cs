using System.Collections;
using UnityEngine;
using Google.Play.AppUpdate;
using Google.Play.Common;
using TMPro;

public class GoogleUpdateManager : MonoBehaviour
{
    [Header("Интерфейс обновления")]
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("Затемняющая панель-блокировщик")]
    [SerializeField] private GameObject loadingOverlayPanel;

    private AppUpdateManager _appUpdateManager;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            SetOverlayActive(false); // Выключаем шторку, если нет сети
            UpdateStatus("");
            return;
        }

        _appUpdateManager = new AppUpdateManager();
        StartCoroutine(CheckForUpdates());
#else
        // В редакторе сразу отключаем шторку и пропускаем проверку
        Debug.Log("[GoogleUpdate] Проверка пропущена в редакторе.");
        SetOverlayActive(false);
        UpdateStatus("");
#endif
    }

    private IEnumerator CheckForUpdates()
    {
        // Включаем черную панель и пишем статус
        SetOverlayActive(true);
        UpdateStatus("Проверка обновлений...");

        PlayAsyncOperation<AppUpdateInfo, AppUpdateErrorCode> appUpdateInfoOperation =
            _appUpdateManager.GetAppUpdateInfo();

        yield return appUpdateInfoOperation;

        if (appUpdateInfoOperation.IsSuccessful)
        {
            var appUpdateInfoResult = appUpdateInfoOperation.GetResult();

            if (appUpdateInfoResult.UpdateAvailability == UpdateAvailability.UpdateAvailable)
            {
                UpdateStatus("Найдено обновление! Запуск установки...");
                // Панель остается включенной, пока открывается окно Google Play

                if (appUpdateInfoResult.IsUpdateTypeAllowed(AppUpdateOptions.ImmediateAppUpdateOptions()))
                {
                    var appUpdateOptions = AppUpdateOptions.ImmediateAppUpdateOptions();
                    var startUpdateRequest = _appUpdateManager.StartUpdate(appUpdateInfoResult, appUpdateOptions);

                    yield return startUpdateRequest;
                }
            }
            else
            {
                // Обновлений нет — показываем статус и убираем шторку
                UpdateStatus("У вас последняя версия игры");
                yield return new WaitForSeconds(1.0f);
                UpdateStatus("");
                SetOverlayActive(false);
            }
        }
        else
        {
            // Ошибка сети — пишем статус, убираем шторку и пускаем в игру
            UpdateStatus("Не удалось проверить обновления");
            yield return new WaitForSeconds(1.5f);
            UpdateStatus("");
            SetOverlayActive(false);
        }
    }

    private void UpdateStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
            statusText.gameObject.SetActive(!string.IsNullOrEmpty(message));
        }
    }

    private void SetOverlayActive(bool isActive)
    {
        if (loadingOverlayPanel != null)
        {
            loadingOverlayPanel.SetActive(isActive);
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && _appUpdateManager != null)
        {
            _appUpdateManager.GetAppUpdateInfo().Completed += op =>
            {
                if (op.IsSuccessful)
                {
                    var result = op.GetResult();
                    if (result.UpdateAvailability == UpdateAvailability.DeveloperTriggeredUpdateInProgress)
                    {
                        _appUpdateManager.StartUpdate(result, AppUpdateOptions.ImmediateAppUpdateOptions());
                    }
                }
            };
        }
    }
}
