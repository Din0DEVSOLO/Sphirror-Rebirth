using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using TMPro;

public class LanguageDropdownSwitch : MonoBehaviour
{
    public TMP_Dropdown languageDropdown; // Если используешь TMP_Dropdown, замени на TMP_Dropdown

    private List<Locale> availableLocales;

    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;

        availableLocales = LocalizationSettings.AvailableLocales.Locales;

        PopulateDropdown();
        LoadSavedLanguage();

        languageDropdown.onValueChanged.AddListener(OnDropdownValueChanged);
    }

    void PopulateDropdown()
    {
        languageDropdown.ClearOptions();

        List<string> options = new List<string>();
        foreach (var locale in availableLocales)
        {
            options.Add(locale.LocaleName); // Можно заменить на locale.Identifier.Code для краткости
        }

        languageDropdown.AddOptions(options);
    }

    void LoadSavedLanguage()
    {
        string savedLangCode = PlayerPrefs.GetString("SelectedLanguage", "");

        Locale selectedLocale = null;

        if (!string.IsNullOrEmpty(savedLangCode))
        {
            selectedLocale = LocalizationSettings.AvailableLocales.GetLocale(new LocaleIdentifier(savedLangCode));
        }

        if (selectedLocale == null)
        {
            selectedLocale = LocalizationSettings.AvailableLocales.GetLocale(Application.systemLanguage);
        }

        if (selectedLocale == null)
        {
            selectedLocale = availableLocales[0];
            Debug.LogWarning("Using default language");
        }

        LocalizationSettings.SelectedLocale = selectedLocale;
        languageDropdown.value = availableLocales.IndexOf(selectedLocale);
    }

    void OnDropdownValueChanged(int index)
    {
        Locale selectedLocale = availableLocales[index];
        LocalizationSettings.SelectedLocale = selectedLocale;
        PlayerPrefs.SetString("SelectedLanguage", selectedLocale.Identifier.Code);
        PlayerPrefs.Save();
        Debug.Log("Language changed to: " + selectedLocale.LocaleName);
    }
}
