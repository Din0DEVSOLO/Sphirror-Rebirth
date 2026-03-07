using UnityEngine;

public class FPSUnlock : MonoBehaviour
{
    void Awake()
    {
        Application.targetFrameRate = 120;

    }
}
