using UnityEngine;

public class AchievementFinishTrigger : MonoBehaviour
{
    private void OnEnable()
    {
        // Этот метод автоматически срабатывает в момент, когда объект становится Active
        Debug.Log("[AchievementFinishTrigger] Панель финиша активирована! Проверяем ачивку...");

        // Проверяем, получал ли игрок эту ачивку ранее
        if (PlayerPrefs.GetInt("HandshakeAchievementUnlocked", 0) == 0)
        {
            // Вызываем наш менеджер ачивок
            if (AchievementsManager.Instance != null)
            {
                AchievementsManager.Instance.Unlock(AchievementsManager.GameAchievement.FirstHandshake);

                // Сохраняем флаг, чтобы больше не спамить запросами при повторных прохождениях
                PlayerPrefs.SetInt("HandshakeAchievementUnlocked", 1);
                PlayerPrefs.Save();
            }
            else
            {
                Debug.LogError("[AchievementFinishTrigger] AchievementsManager не найден на сцене!");
            }
        }
    }
}
