using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] Image loadingIcon; // Ссылка на картинку
    [SerializeField] string sceneToLoad = "NextScene";

    void Start()
    {
        StartCoroutine(LoadSceneAsync());
    }

    void Update()
    {
        if (loadingIcon != null)
        {
            // Вращение картинки
            loadingIcon.transform.Rotate(Vector3.forward * -200f * Time.deltaTime);
        }
    }

    IEnumerator LoadSceneAsync()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneToLoad);
        asyncLoad.allowSceneActivation = false;

        // Ждем пока сцена загрузится
        while (!asyncLoad.isDone)
        {
            // Когда загрузка почти завершена (progress >= 0.9f), активируем сцену
            if (asyncLoad.progress >= 0.9f)
            {
                asyncLoad.allowSceneActivation = true;
            }
            yield return null;
        }
    }
}