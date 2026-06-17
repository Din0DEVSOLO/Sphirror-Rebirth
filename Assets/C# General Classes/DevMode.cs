using UnityEngine;

public class DevMode : MonoBehaviour
{
    public void Deletekeys()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("All keys deleted");
    }

                                         
}

