namespace SEngine.Localization;

public class SystemLanguage
{
	public static string[] LanguageToString = new string[12]
	{
		"English", "German", "Spanish", "Portuguese", "French", "Italian", "Russian", "Japanese", "Chinese_Simplified", "Chinese_Traditional",
		"Korean", "Vietnamese"
	};

	public static Language GetSystemLanguage()
	{
		Language language = Language.English;
		return AndroidLanguageParser.GetAndroidLanguage();
	}
}
