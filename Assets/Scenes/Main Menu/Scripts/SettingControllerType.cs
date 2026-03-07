using UnityEngine;
using UnityEngine.UI;

public class SettingControllerType : MonoBehaviour
{
    [SerializeField] Button[] ControllerSelected;

    public string ClassicController = "ClassicController";
    public string AccelerometerController = "AccelerometerController";

    private void Awake()
    {
        if (PlayerPrefs.HasKey(ClassicController))
        {
            ControllerSelected[0].interactable = false;
            ControllerSelected[1].interactable = true;
        }
        if (PlayerPrefs.HasKey(AccelerometerController))
        {
            ControllerSelected[0].interactable = true;
            ControllerSelected[1].interactable = false;
        }
    }

         public void ClassicControllerSelected()
    {
        ControllerSelected[0].interactable = false;
        ControllerSelected[1].interactable = true;
        PlayerPrefs.SetInt(ClassicController, 1);
        PlayerPrefs.DeleteKey(AccelerometerController);
    }

    public void AccelerometerSelected()
    {
        ControllerSelected[0].interactable = true;
        ControllerSelected[1].interactable = false;
        PlayerPrefs.SetInt(AccelerometerController, 1);
        PlayerPrefs.DeleteKey(ClassicController);
    }

}

