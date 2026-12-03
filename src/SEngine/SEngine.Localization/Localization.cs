using System;
using System.Collections.Generic;
using System.Linq;
using SEngine.FileInOut;

namespace SEngine.Localization;

public static class Localization
{
	private static string setupError = "SETUP NOT COMPLETE";

	private static readonly string stringIDColumnName = "Enum";

	private static string[] stringConversionTable = new string[1];

	private static string[] stringConversionBackupTable = new string[1];

	private static string[] stringConversionStringIDTable = new string[1];

	private static string localizationRootFilePath = "Languages";

	private static int selectedLanguage = 0;

	private static int stringIDCount = 0;

	private static int languageCount = 0;

	private static string[] languageToString = SystemLanguage.LanguageToString;

	private static bool isSetup = false;

	private static string CurrentLanguage = "English";

	private static bool usingLocalizedText = false;

	public static bool AddIDToAllStringsForCrowdSource = false;

	public static bool SetupLocalization(int language, int maxStringIDs, int maxLanguages, string[] languageEnumToString, string localizationRootPath)
	{
		string language2;
		if (language < languageEnumToString.Count())
		{
			language2 = languageEnumToString[language];
		}
		else
		{
			if (languageToString.Count() <= 0)
			{
				return false;
			}
			language2 = languageEnumToString[0];
		}
		return SetupLocalization(language2, maxStringIDs, maxLanguages, languageEnumToString, localizationRootPath);
	}

	public static bool SetupLocalization(string language, int maxStringIDs, int maxLanguages, string[] languageEnumToString, string localizationRootPath)
	{
		int num = Array.IndexOf(languageEnumToString, language);
		if (num < 0)
		{
			if (languageEnumToString.Count() <= 0)
			{
				return false;
			}
			num = 0;
			language = languageEnumToString[num];
		}
		CSVFileReader cSVFileReader = new CSVFileReader();
		if (cSVFileReader.Read(localizationRootPath + "\\" + GetLanguageFileSubdirectoryPath(language)))
		{
			int columnIndexFromName = cSVFileReader.GetColumnIndexFromName(language);
			if (columnIndexFromName != -1 && cSVFileReader.GetColumn(columnIndexFromName, 1, out var column))
			{
				RegisterWords(column, maxStringIDs, ref stringConversionTable);
				if (num != 0)
				{
					CSVFileReader cSVFileReader2 = new CSVFileReader();
					string text = languageEnumToString[0];
					if (cSVFileReader2.Read(localizationRootPath + "\\" + GetLanguageFileSubdirectoryPath(text)))
					{
						int columnIndexFromName2 = cSVFileReader2.GetColumnIndexFromName(text);
						if (cSVFileReader2.GetColumn(columnIndexFromName2, 1, out var column2))
						{
							RegisterWords(column2, maxStringIDs, ref stringConversionBackupTable);
						}
					}
				}
				columnIndexFromName = cSVFileReader.GetColumnIndexFromName(stringIDColumnName);
				if (columnIndexFromName != -1 && cSVFileReader.GetColumn(columnIndexFromName, 1, out column))
				{
					RegisterWords(column, maxStringIDs, ref stringConversionStringIDTable);
					selectedLanguage = num;
					stringIDCount = maxStringIDs;
					languageCount = maxLanguages;
					languageToString = languageEnumToString;
					localizationRootFilePath = localizationRootPath;
					isSetup = true;
					return true;
				}
			}
		}
		if (num == 0)
		{
			FlagSettings.AddHyphensToParagraphs = true;
		}
		return false;
	}

	public static bool SetupLocalization(int maxStringIDs, int maxLanguages, string[] languageEnumToString, string localizationRootPath)
	{
		return SetupLocalization(selectedLanguage, maxStringIDs, maxLanguages, languageEnumToString, localizationRootPath);
	}

	public static bool ReloadLocalization()
	{
		return SetupLocalization(selectedLanguage, stringIDCount, languageCount, languageToString, localizationRootFilePath);
	}

	public static string GetText(int id)
	{
		if (isSetup)
		{
			string text = "";
			bool flag = false;
			if (id < stringConversionTable.Count() && stringConversionTable[id].Count() > 0)
			{
				text = ((!AddIDToAllStringsForCrowdSource) ? stringConversionTable[id] : (id + stringConversionTable[id]));
				flag = true;
			}
			else
			{
				flag = false;
			}
			if (text.ToUpper() == "MISSING")
			{
				flag = false;
			}
			if (!flag && selectedLanguage != 0 && id < stringConversionBackupTable.Count() && stringConversionBackupTable[id].Count() > 0)
			{
				text = ((!AddIDToAllStringsForCrowdSource) ? stringConversionBackupTable[id] : (id + stringConversionBackupTable[id]));
				flag = true;
			}
			if (flag)
			{
				return text;
			}
			if (id < stringConversionStringIDTable.Count() && stringConversionStringIDTable[id].Count() > 0)
			{
				if (AddIDToAllStringsForCrowdSource)
				{
					return id + stringConversionTable[id];
				}
				return stringConversionTable[id];
			}
		}
		return setupError;
	}

	public static string GetText(string str)
	{
		return str;
	}

	public static string GetText(string str, int id)
	{
		if (usingLocalizedText)
		{
			return GetText(id);
		}
		return str;
	}

	public static void SetUsingLocalizedText(bool isUsingLocalizedText)
	{
		usingLocalizedText = isUsingLocalizedText;
	}

	public static bool GetUsingLocalizedText()
	{
		return usingLocalizedText;
	}

	public static void SetUserLanguage(Language language)
	{
		SetLanguageString(SystemLanguage.LanguageToString[(int)language]);
		if (selectedLanguage != (int)language)
		{
			selectedLanguage = (int)language;
			ReloadLocalization();
		}
	}

	public static int GetLanguage()
	{
		return selectedLanguage;
	}

	public static string GetLanguageFileSubdirectoryPath(string language)
	{
		return language + "\\" + language + ".csv";
	}

	public static void SetLanguageString(string NewLanguage)
	{
		bool flag = false;
		for (int i = 0; i < SystemLanguage.LanguageToString.Length; i++)
		{
			if (NewLanguage == SystemLanguage.LanguageToString[i])
			{
				flag = true;
			}
		}
		if (flag)
		{
			CurrentLanguage = NewLanguage;
		}
	}

	public static string GetSystemLanguage()
	{
		return SystemLanguage.LanguageToString[(int)SystemLanguage.GetSystemLanguage()];
	}

	private static void RegisterWords(List<string> words, int maxSize, ref string[] table)
	{
		if (table.Count() < maxSize)
		{
			table = new string[maxSize];
		}
		int num = table.Count();
		if (words.Count < table.Count())
		{
			num = words.Count();
		}
		for (int i = 0; i < num; i++)
		{
			table[i] = words[i];
		}
	}
}
