using Unity.VisualScripting;
using UnityEngine;

public class GurinAndMalon : MonoBehaviour
{
    [SerializeField] GameObject VirtualButtons;
    [SerializeField] GameObject[] Penguin;
    [SerializeField] AudioSource Music;

    private bool rotated = false;


    void LateUpdate()
    {
        if(VirtualButtons.activeSelf==false && !rotated)
        {
            Penguin[0].transform.Rotate(0, 90, 0);
            Penguin[1].transform.Rotate(0, -90, 0);
            rotated = true;
            Music.Pause();
        }

    }
}
