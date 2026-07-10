using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LastStageControlls : MonoBehaviour
{
    private AudioSource ButtonSound;
    [SerializeField] AudioClip ButtonClip;
    [SerializeField] AudioClip Button2Clip;
    [SerializeField] GameObject RuleText;
    [SerializeField] GameObject FoundGemsPanel;
    [SerializeField] GameObject LoadingScreen;
    [SerializeField] Button FinalChallengeButton;

    public string Level60Complete;
    public string[] FoundGems;

    private void Start()
    {
        // Получаем компонент AudioSource из текущего объекта или создаем новый, если его нет
        ButtonSound = GetComponent<AudioSource>();
        if (ButtonSound == null)
        {
            ButtonSound = gameObject.AddComponent<AudioSource>();
        }

        LoadingScreen.SetActive(false);
    }

    private void Awake()
    {
        bool allGemsFound = true;

        if (PlayerPrefs.GetInt(Level60Complete) == 1)
        {
            for (int i = 0; i < FoundGems.Length; i++)
            {
                if (PlayerPrefs.GetInt(FoundGems[i]) != 1)
                {
                    allGemsFound = false;
                    break;
                }
            }

            FoundGemsPanel.SetActive(!allGemsFound);
            RuleText.SetActive(!allGemsFound);
            FinalChallengeButton.interactable = allGemsFound;

            // ЕСЛИ ВСЕ ГЕМЫ НАЙДЕНЫ — ТРИГГЕРИМ АЧИВКУ
            if (allGemsFound)
            {
                // ИСПРАВЛЕНО: Лог приведен к точному стандарту HoleScript
                Debug.Log("[LastStageControlls] Все гемы собраны и 60 уровень пройден! Отправляем запрос на ачивку: IconGems");

                if (AchievementsManager.Instance != null)
                {
                    AchievementsManager.Instance.Unlock(AchievementsManager.GameAchievement.IconGems);
                }
                else
                {
                    // ИСПРАВЛЕНО: Ошибка приведена к точному стандарту HoleScript
                    Debug.LogError("[LastStageControlls] Ошибка! AchievementsManager не найден. Убедитесь, что объект с ним создан при старте игры.");
                }
            }
        }
        else
        {
            FoundGemsPanel.SetActive(true);
            RuleText.SetActive(true);
            FinalChallengeButton.interactable = false;
        }
    }

    public void Sound()
    {
        ButtonSound.clip = ButtonClip;
        ButtonSound.Play();
    }

    public void Sound2()
    {
        ButtonSound.clip = Button2Clip;
        ButtonSound.Play();
    }

    public void StagesPressed()
    {
        SceneManager.LoadScene("Stages");
    }

    public void FinalChallengePressed()
    {
        LoadingScreen.SetActive(true);
    }
}
