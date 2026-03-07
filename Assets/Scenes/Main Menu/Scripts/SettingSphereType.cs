using UnityEngine;
using UnityEngine.UI;

public class SettingSphereType : MonoBehaviour
{
    [SerializeField] Button[] SphereSelected;
    public string BlueSphere = "BlueSphere";
    public string RedSphere = "RedSphere";

    private void Awake()
    {
        

        if (PlayerPrefs.HasKey(BlueSphere))
        {
            SphereSelected[0].interactable = false;
            SphereSelected[1].interactable = true;
        }
        if (PlayerPrefs.HasKey(RedSphere))
        {
            SphereSelected[0].interactable = true;
            SphereSelected[1].interactable = false;
        }

    }

    public void BlueSphereSelected()
    {
        SphereSelected[0].interactable = false;
        SphereSelected[1].interactable = true;
        PlayerPrefs.SetInt(BlueSphere, 1);
        PlayerPrefs.DeleteKey(RedSphere);
    }

    public void RedSphereSelected()
    {
        SphereSelected[0].interactable = true;
        SphereSelected[1].interactable = false;
        PlayerPrefs.SetInt(RedSphere, 1);
        PlayerPrefs.DeleteKey(BlueSphere);
    }
    
    
}
