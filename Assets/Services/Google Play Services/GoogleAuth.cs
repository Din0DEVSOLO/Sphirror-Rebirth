using UnityEngine;
using GooglePlayGames;
using GooglePlayGames.BasicApi;

public class GoogleAuth : MonoBehaviour
{
    void Start()
    {
        // В новых версиях плагина конфигурация больше не нужна!
        // Достаточно просто активировать платформу одной строчкой:
        PlayGamesPlatform.Activate();

        // Запускаем автоматическую фоновую авторизацию при старте сцены
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
    }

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
}
