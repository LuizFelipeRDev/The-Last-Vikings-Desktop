using System.Globalization;

namespace SEngine.Localization;

internal class AndroidLanguageParser
{
	public static Language GetAndroidLanguage()
	{
		Language result = Language.English;
		string text = "";
		try
		{
			CultureInfo culture = CultureInfo.CurrentUICulture;
			text = culture.TwoLetterISOLanguageName;
			if (text == "zh")
			{
				if (culture.Name.Contains("Hant") || culture.Name.Contains("TW") || culture.Name.Contains("HK"))
				{
					return Language.Chinese_Traditional;
				}
				return Language.Chinese_Simplified;
			}
		}
		catch
		{
		}
		switch (text)
		{
		case "de":
			result = Language.German;
			break;
		case "es":
			result = Language.Spanish;
			break;
		case "pt":
			result = Language.Portuguese;
			break;
		case "fr":
			result = Language.French;
			break;
		case "it":
			result = Language.Italian;
			break;
		case "ru":
			result = Language.Russian;
			break;
		case "ja":
			result = Language.Japanese;
			break;
		case "ko":
			result = Language.Korean;
			break;
		case "vi":
			result = Language.Vietnamese;
			break;
		}
		return result;
	}
}
