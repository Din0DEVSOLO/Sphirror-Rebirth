using UnityEngine;

public class PlatformUpdateController : MonoBehaviour
{
    [Header("Платформенные менеджеры")]
    [SerializeField] private GameObject androidUpdateManager;
    [SerializeField] private GameObject iosUpdateManager; // Задел на будущее

    private void Awake()
    {
        // Защищаем всю систему обновлений (включая дочерние объекты) от удаления при смене сцен
        DontDestroyOnLoad(gameObject);

        // По умолчанию выключаем дочерние объекты, чтобы они не стартовали раньше времени
        if (androidUpdateManager != null) androidUpdateManager.SetActive(false);
        if (iosUpdateManager != null) iosUpdateManager.SetActive(false);

        // Включаем только тот менеджер, который соответствует текущей платформе
#if UNITY_ANDROID && !UNITY_EDITOR
        if (androidUpdateManager != null) androidUpdateManager.SetActive(true);
#elif UNITY_IOS && !UNITY_EDITOR
        if (iosUpdateManager != null) iosUpdateManager.SetActive(true);
#else
        // В редакторе Unity на ПК выключаем платформенную логику, чтобы избежать ошибок JNI
        Debug.Log("[UpdateManager] Запущено в Редакторе. Проверка платформ отключена.");
#endif
    }
}
