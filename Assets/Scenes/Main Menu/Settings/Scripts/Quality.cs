using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class Quality : MonoBehaviour
{
    Resolution[] rsl;
    List<string> resolutions;
    [SerializeField] TMP_Dropdown dropdown;

    public void SetQuality(int q)
    {
        QualitySettings.SetQualityLevel(q);
    }

    void Start()
    {
        dropdown.ClearOptions();
        dropdown.AddOptions(QualitySettings.names.ToList());
        dropdown.value = QualitySettings.GetQualityLevel();

    }

    public void SetQuality()
    {
        QualitySettings.SetQualityLevel(dropdown.value);
    }
}
