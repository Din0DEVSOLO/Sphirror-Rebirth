using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class LocaleManager : MonoBehaviour
{
    void Awake()
    {
        var locales = LocalizationSettings.AvailableLocales.Locales;

        // Скрываем французский
        var localeToHide = locales.Find(l => l.Identifier.Code == "ru");
        if (localeToHide != null)
        {
            locales.Remove(localeToHide);
        }

        // Проверяем выбранную локаль
        if (LocalizationSettings.SelectedLocale == null ||
            !locales.Contains(LocalizationSettings.SelectedLocale))
        {
            // Задаём fallback (например, английский)
            var fallback = locales.Find(l => l.Identifier.Code == "en");
            if (fallback != null)
            {
                LocalizationSettings.SelectedLocale = fallback;
            }
        }
    }
}
