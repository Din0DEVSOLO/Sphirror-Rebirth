using UnityEngine;
using UnityEngine.UI;

public class ButtonEventsFinalChallenge : MonoBehaviour
{
    // ИСПРАВЛЕНО: Теперь перетаскиваем звезды вручную в инспекторе (ровно 8 штук по порядку от 1 до 8),
    // чтобы избежать сбора лишних Image с самой кнопки или её фона через GetComponentsInChildren.
    [Header("Звезды (Перетащить ровно 8 объектов от 1 до 8)")]
    [SerializeField] private Image[] stars;

    public string Stars;
    [HideInInspector] public ScoreManager _scoreManager;

    void Start()
    {
        // Проверяем, что массив звезд заполнен правильно
        if (stars == null || stars.Length < 8)
        {
            Debug.LogError($"[ButtonEventsFinalChallenge] На объекте {gameObject.name} не настроен массив из 8 звезд в инспекторе!");
            return;
        }

        // ШАГ 1: Принудительный базовый сброс всех 8 звезд в темный полупрозрачный цвет,
        // чтобы при переигрывании или отсутствии рекорда они не горели белым.
        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] != null)
            {
                stars[i].color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
            }
        }

        // ШАГ 2: Считываем рекорд и окрашиваем звезды каскадом сверху вниз
        int earnedStars = PlayerPrefs.GetInt(Stars, 0);

        if (earnedStars == 1)
        {
            if (stars[0] != null) stars[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f); // Бронза
        }
        else if (earnedStars == 2)
        {
            if (stars[0] != null) stars[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (stars[1] != null) stars[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f); // Серебро
        }
        else if (earnedStars == 3)
        {
            if (stars[0] != null) stars[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (stars[1] != null) stars[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (stars[2] != null) stars[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f); // Золото
        }
        else if (earnedStars == 4)
        {
            if (stars[0] != null) stars[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (stars[1] != null) stars[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (stars[2] != null) stars[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (stars[3] != null) stars[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f); // Платина
        }
        else if (earnedStars == 5)
        {
            if (stars[0] != null) stars[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (stars[1] != null) stars[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (stars[2] != null) stars[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (stars[3] != null) stars[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (stars[4] != null) stars[4].color = new Color(0.0f, 1.0f, 0.1782589f, 1.0f); // Зеленая
        }
        else if (earnedStars == 6)
        {
            if (stars[0] != null) stars[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (stars[1] != null) stars[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (stars[2] != null) stars[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (stars[3] != null) stars[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (stars[4] != null) stars[4].color = new Color(0.0f, 1.0f, 0.1782589f, 1.0f);
            if (stars[5] != null) stars[5].color = new Color(1.0f, 0.0f, 0.06511307f, 1.0f); // Красная
        }
        else if (earnedStars == 7)
        {
            if (stars[0] != null) stars[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (stars[1] != null) stars[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (stars[2] != null) stars[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (stars[3] != null) stars[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (stars[4] != null) stars[4].color = new Color(0.0f, 1.0f, 0.1782589f, 1.0f);
            if (stars[5] != null) stars[5].color = new Color(1.0f, 0.0f, 0.06511307f, 1.0f);
            if (stars[6] != null) stars[6].color = new Color(1.0f, 0.0f, 0.8999224f, 1.0f); // Розовая
        }
        else if (earnedStars == 8)
        {
            if (stars[0] != null) stars[0].color = new Color(0.8f, 0.5f, 0.2f, 1.0f);
            if (stars[1] != null) stars[1].color = new Color(0.75f, 0.75f, 0.75f, 1.0f);
            if (stars[2] != null) stars[2].color = new Color(1.0f, 0.84f, 0.0f, 1.0f);
            if (stars[3] != null) stars[3].color = new Color(0.9f, 0.89f, 0.89f, 1.0f);
            if (stars[4] != null) stars[4].color = new Color(0.0f, 1.0f, 0.1782589f, 1.0f);
            if (stars[5] != null) stars[5].color = new Color(1.0f, 0.0f, 0.06511307f, 1.0f);
            if (stars[6] != null) stars[6].color = new Color(1.0f, 0.0f, 0.8999224f, 1.0f);
            // ИСПРАВЛЕНО: Заменен ваш прошлый цвет (дать белый) на Настоящий Океанический (Ярко-бирюзовый)
            if (stars[7] != null) stars[7].color = new Color(0.0f, 0.85f, 1.0f, 1.0f);
        }
    }
}
