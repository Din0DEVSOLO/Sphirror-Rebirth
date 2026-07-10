using UnityEngine;

public class SceneStartAchievementTrigger : MonoBehaviour
{
    [Header("Настройки достижения")]
    [Tooltip("Выберите из списка ачивку, которая откроется при старте этой сцены")]
    public AchievementsManager.GameAchievement achievementToUnlock;

    void Start()
    {
        // Проверяем, существует ли главный менеджер достижений в игре
        if (AchievementsManager.Instance != null)
        {
            Debug.Log($"[SceneStartAchievementTrigger] Сцена запущена. Отправляем запрос на ачивку: {achievementToUnlock}");

            // Вызываем разблокировку выбранной в инспекторе ачивки через синглтон
            AchievementsManager.Instance.Unlock(achievementToUnlock);
        }
        else
        {
            Debug.LogError("[SceneStartAchievementTrigger] Ошибка! AchievementsManager не найден. Убедитесь, что объект с ним создан при старте игры.");
        }
    }
}
