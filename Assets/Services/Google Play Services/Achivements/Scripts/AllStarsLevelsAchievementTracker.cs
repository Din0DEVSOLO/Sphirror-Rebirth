using UnityEngine;

public class AllStarsLevelsAchievementTracker : MonoBehaviour
{
    // Сюда перетаскиваем все 60 объектов кнопок из иерархии (сцены)
    [Header("Список всех 60 кнопок уровней")]
    [SerializeField] private ButtonEvents[] allLevelButtons;

    void Start()
    {
        CheckAllLevelsPerfect();
    }

    private void CheckAllLevelsPerfect()
    {
        // Если массив пустой или вы забыли перетащить кнопки, выходим, чтобы не было ошибок
        if (allLevelButtons == null || allLevelButtons.Length == 0)
        {
            Debug.LogWarning("[AllStarsLevelsAchievementTracker] Массив кнопок пуст! Перетащите кнопки уровней в инспекторе.");
            return;
        }

        bool isAllPerfect = true;

        // Перебираем каждую кнопку в массиве
        foreach (ButtonEvents button in allLevelButtons)
        {
            if (button != null)
            {
                // Проверяем, сохранен ли для этой конкретной кнопки максимальный результат (4 звезды)
                if (PlayerPrefs.GetInt(button.Stars) < 4)
                {
                    isAllPerfect = false;
                    break; // Найдена кнопка без 4 звезд, дальше проверять нет смысла
                }
            }
        }

        // Если цикл завершился и флаг остался true — значит, абсолютно все кнопки имеют максимальный результат
        if (isAllPerfect)
        {
            Debug.Log($"[AllStarsLevelsAchievementTracker] Успех! Все {allLevelButtons.Length} уровней пройдены на 4 звезды. Отправляем запрос на ачивку: IconStar");

            if (AchievementsManager.Instance != null)
            {
                AchievementsManager.Instance.Unlock(AchievementsManager.GameAchievement.IconStar);
            }
            else
            {
                Debug.LogError("[AllStarsLevelsAchievementTracker] Ошибка! AchievementsManager не найден. Убедитесь, что объект с ним создан при старте игры.");
            }
        }
        else
        {
            Debug.Log("[AllStarsLevelsAchievementTracker] Проверка ачивки IconStar: игроком пройдены еще не все уровни на 4 звезды.");
        }
    }
}
