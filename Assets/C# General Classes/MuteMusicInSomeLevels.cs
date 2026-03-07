using UnityEngine;

public class MuteMusicInSomeLevels : MonoBehaviour
{
    [SerializeField] GameObject VirtualButtons;
    [SerializeField] AudioSource Music;

    void Update()
    {
        if (VirtualButtons.activeSelf == false)
        {
            Music.Pause();
        }

    }
}
