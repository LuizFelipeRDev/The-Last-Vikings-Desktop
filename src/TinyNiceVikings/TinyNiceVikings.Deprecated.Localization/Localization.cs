using System;
using System.Collections.Generic;
using System.Linq;
using SEngine.FileInOut;

namespace TinyNiceVikings.Deprecated.Localization;

internal static class Localization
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

	private static string[] languageToString;

	private static bool isSetup = false;

	private static bool usingLocalizedText = true;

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
		return false;
	}

	public static bool SetupLocalization(int maxStringIDs, int maxLanguages, string[] languageEnumToString, string localizationRootPath)
	{
		return SetupLocalization(GetSystemLanguage(), maxStringIDs, maxLanguages, languageEnumToString, localizationRootPath);
	}

	public static bool ReloadLocalization()
	{
		return SetupLocalization(selectedLanguage, stringIDCount, languageCount, languageToString, localizationRootFilePath);
	}

	public static string GetText(int id)
	{
		if (isSetup)
		{
			if (id < stringConversionTable.Count() && stringConversionTable[id].Count() > 0)
			{
				if (AddIDToAllStringsForCrowdSource)
				{
					return id + stringConversionTable[id];
				}
				return stringConversionTable[id];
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

	public static int GetLanguage()
	{
		return selectedLanguage;
	}

	private static string GetLanguageFileSubdirectoryPath(string language)
	{
		return language + "\\" + language + ".csv";
	}

	private static string GetSystemLanguage()
	{
		return "English";
	}

	private static void RegisterWords(List<string> words, int maxSize, ref string[] table)
	{
		if (table.Count() < maxSize)
		{
			table = new string[maxSize];
		}
		for (int i = 0; i < table.Count(); i++)
		{
			table[i] = words[i];
		}
	}
}
