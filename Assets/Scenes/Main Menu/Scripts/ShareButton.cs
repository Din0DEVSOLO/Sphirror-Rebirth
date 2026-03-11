using UnityEngine;

public class ShareButton : MonoBehaviour
{
    public void ShareClick()
    {
        Application.OpenURL("https://play.google.com/store/apps/details?id=com.Din0dev.Sphirror.Rebirth&hl=ru" + Application.identifier);
    }

}
