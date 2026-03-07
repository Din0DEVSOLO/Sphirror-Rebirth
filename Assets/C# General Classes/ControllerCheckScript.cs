using UnityEngine;

public class ControllerCheckScript : MonoBehaviour
{
    public MonoBehaviour[] BlueSphereController; 
    public MonoBehaviour[] RedSphereController;

    public string ClassicController = "ClassicController";
    public string AccelerometerController = "AccelerometerController";

    private void Awake()
    {
        if (PlayerPrefs.HasKey(ClassicController) && !PlayerPrefs.HasKey(ClassicController) || !PlayerPrefs.HasKey(AccelerometerController))
        {
            BlueSphereController[0].enabled = true;
            BlueSphereController[1].enabled = false;
            RedSphereController[0].enabled = true;
            RedSphereController[1].enabled = false;
        }

        if (PlayerPrefs.HasKey(ClassicController))
            {

            BlueSphereController[0].enabled = true;
            BlueSphereController[1].enabled = false;
            RedSphereController[0].enabled = true;
            RedSphereController[1].enabled = false;
        }

        if (PlayerPrefs.HasKey(AccelerometerController))
        {
            BlueSphereController[0].enabled = false;
            BlueSphereController[1].enabled = true;
            RedSphereController[0].enabled = false;
            RedSphereController[1].enabled = true;
        }

    }

}
