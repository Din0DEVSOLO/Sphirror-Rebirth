using UnityEngine;

// Исправлено: Обернули пространства имен плагина под Android
#if UNITY_ANDROID
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#endif

public class GoogleAuth : MonoBehaviour
{
    void Start()
    {
#if UNITY_ANDROID
        // В новых версиях плагина конфигурация больше не нужна!
        // Достаточно просто активировать платформу одной строчкой:
        PlayGamesPlatform.Activate();

        // Запускаем автоматическую фоновую авторизацию при старте сцены
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
#else
        Debug.Log("[GoogleAuth] Авторизация Google Play Игры пропущена: текущая платформа не поддерживает эти сервисы.");
#endif
    }

#if UNITY_ANDROID
    // Этот метод автоматически сработает после ответа от серверов Google
    internal void ProcessAuthentication(SignInStatus status)
    {
        if (status == SignInStatus.Success)
        {
            Debug.Log("--- GPGS SUCCESS: Успешный вход в Google Play Игры! ---");
            // Прогресс игрока успешно подвязан, можно переходить к загрузке данных
        }
        else
        {
            Debug.LogWarning("--- GPGS WARNING: Автоматический вход не удался. Статус: " + status + " ---");
            // Игрок либо отменил вход, либо отсутствует интернет/настройки в консоли. 
        }
    }
#endif
}
