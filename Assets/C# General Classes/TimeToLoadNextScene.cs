using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class TimeToLoadNextScene : MonoBehaviour
{
    [SerializeField] private string SceneName;
    [SerializeField] private float delay;


    void Awake()
    {
        StartCoroutine(LoadSceneAfterDelay());
    }


    IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(SceneName);
    }
}

