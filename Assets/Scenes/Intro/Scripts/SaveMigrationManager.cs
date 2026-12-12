using UnityEngine;

public class SaveMigrationManager : MonoBehaviour
{
    public const int CURRENT_SAVE_VERSION = 2;
    public const string SAVE_VERSION_KEY = "SaveDataVersion";

    private void Awake()
    {
        CheckAndMigrateSaves();
    }

    private void CheckAndMigrateSaves()
    {
        int savedVersion = PlayerPrefs.GetInt(SAVE_VERSION_KEY, 0);

        if (savedVersion == CURRENT_SAVE_VERSION)
        {
            return;
        }

        // Проверяем и JSON-сохранение, и открытие 2-го уровня
        bool hasOldSaveData = PlayerPrefs.HasKey("SaveKey") || PlayerPrefs.HasKey("Open Level 2");

        if (savedVersion == 0 && hasOldSaveData)
        {
            Debug.Log("[Migration] Найдены старые сохранения. Выполняется полный сброс.");
            PlayerPrefs.DeleteAll();
        }
        else
        {
            Debug.Log("[Migration] Чистая установка игры.");
        }

        PlayerPrefs.SetInt(SAVE_VERSION_KEY, CURRENT_SAVE_VERSION);
        PlayerPrefs.Save();
    }
}
