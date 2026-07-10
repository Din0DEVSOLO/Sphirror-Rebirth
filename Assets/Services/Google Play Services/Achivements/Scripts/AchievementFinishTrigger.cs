using UnityEngine;

public class AchievementFinishTrigger : MonoBehaviour
{
    [Header("Настройки финишного достижения")]
    [Tooltip("Выберите из списка ачивку, которая откроется при активации этого объекта")]
    public AchievementsManager.GameAchievement achievementToUnlock;

    private void OnEnable()
    {
        // Этот метод автоматически срабатывает в момент, когда объект становится Active
        Debug.Log($"[AchievementFinishTrigger] Объект активирован! Проверяем ачивку: {achievementToUnlock}...");

        // Автоматически создаем уникальный ключ для PlayerPrefs на основе имени ачивки
        // Например: "UnlockStatus_FirstHandshake", "UnlockStatus_IconAchCat" и т.д.
        string saveKey = "UnlockStatus_" + achievementToUnlock.ToString();

        // Проверяем, получал ли игрок эту конкретную ачивку ранее локально
        if (PlayerPrefs.GetInt(saveKey, 0) == 0)
        {
            // Вызываем наш менеджер ачивок
            if (AchievementsManager.Instance != null)
            {
                AchievementsManager.Instance.Unlock(achievementToUnlock);

                // Сохраняем флаг, чтобы больше не спамить запросами именно для этой ачивки
                PlayerPrefs.SetInt(saveKey, 1);
                PlayerPrefs.Save();

                Debug.Log($"[AchievementFinishTrigger] Локальный флаг для {saveKey} успешно сохранен.");
            }
            else
            {
                Debug.LogError("[AchievementFinishTrigger] AchievementsManager не найден в проекте!");
            }
        }
        else
        {
            Debug.Log($"[AchievementFinishTrigger] Ачивка {achievementToUnlock} уже была открыта ранее. Повторный запрос отменен.");
        }
    }
}
