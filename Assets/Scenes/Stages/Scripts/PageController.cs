using UnityEngine;

public class PageButtonController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    // массив имён страниц (можно настроить в инспекторе)
    [SerializeField]
    private string[] pageNames =
        { "Page 1", "Page 2", "Page 3", "Page 4", "Page 5" };

    private int currentPageIndex;

    private void Start()
    {
        // Загружаем сохранённый индекс
        currentPageIndex = PlayerPrefs.GetInt("SavedPageIndex", 0);

        // При старте сразу активируем нужную страницу
        animator.Play(pageNames[currentPageIndex], 0, 0f);
    }

    public void Page1Pressed()
    {
        GoToPage(0);
    }

    public void Page2Pressed()
    {
        GoToPage(1);
    }

    public void Page3Pressed()
    {
        GoToPage(2);
    }

    public void Page4Pressed()
    {
        GoToPage(3);
    }

    public void Page5Pressed()
    {
        GoToPage(4);
    }

    private void GoToPage(int index)
    {
        if (index < 0 || index >= pageNames.Length) return;

        currentPageIndex = index;
        animator.Play(pageNames[currentPageIndex], 0, 0f);

        PlayerPrefs.SetInt("SavedPageIndex", currentPageIndex);
        PlayerPrefs.Save();
    }
}