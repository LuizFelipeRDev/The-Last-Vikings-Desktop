using System.Linq;
using System.Threading.Tasks;
using SEngine.Localization;

namespace SEngine;

public class FontLoader
{
	public static string GetTextureFileName(SpringFont font, char c)
	{
		string result = "";
		for (int i = 0; i < font.fonts.Count; i++)
		{
			if (font.fonts[i].IsCharacterInThisClass(c))
			{
				result = font.fonts[i].TextureFileName;
				break;
			}
		}
		return result;
	}

	public static void LoadLanguage(Language languageType, SpringFont springFont, bool useThreading = false)
	{
		CharSet charset = FontBase.GetCharSetFromLanguage(languageType);
		if (!useThreading)
		{
			springFont.IsLoadingLanguageFont = true;
			for (int i = 0; i < springFont.fonts.Count(); i++)
			{
				if (FontBase.SharesCharSet(charset, springFont.fonts[i].GetCharSet()) && !springFont.fonts[i].isLoaded)
				{
					springFont.fonts[i].CreateFontSet(springFont.SpringFontDictionary);
					springFont.fonts[i].isLoaded = true;
				}
			}
			springFont.IsLoadingLanguageFont = false;
			return;
		}
		springFont.IsLoadingLanguageFont = true;
		Task task = new Task(delegate
		{
			for (int j = 0; j < springFont.fonts.Count(); j++)
			{
				if (FontBase.SharesCharSet(charset, springFont.fonts[j].GetCharSet()) && !springFont.fonts[j].isLoaded)
				{
					springFont.fonts[j].CreateFontSet(springFont.SpringFontDictionary);
					springFont.fonts[j].isLoaded = true;
				}
			}
			springFont.IsLoadingLanguageFont = false;
		});
		task.Start();
	}

	public static void LoadLanguageOnCharacter(SpringFont springFont, string characters, bool useThreading = true)
	{
		if (!useThreading)
		{
			springFont.IsLoadingLanguageFont = true;
			string text = characters;
			foreach (char inCharacter in text)
			{
				for (int j = 0; j < springFont.fonts.Count(); j++)
				{
					if (springFont.fonts[j].IsCharacterInThisClass(inCharacter) && !springFont.fonts[j].isLoaded)
					{
						springFont.fonts[j].CreateFontSet(springFont.SpringFontDictionary);
						springFont.fonts[j].isLoaded = true;
						break;
					}
				}
			}
			springFont.IsLoadingLanguageFont = false;
			return;
		}
		springFont.IsLoadingLanguageFont = true;
		Task task = new Task(delegate
		{
			string text2 = characters;
			foreach (char inCharacter2 in text2)
			{
				for (int l = 0; l < springFont.fonts.Count(); l++)
				{
					if (springFont.fonts[l].IsCharacterInThisClass(inCharacter2) && !springFont.fonts[l].isLoaded)
					{
						springFont.fonts[l].CreateFontSet(springFont.SpringFontDictionary);
						springFont.fonts[l].isLoaded = true;
						break;
					}
				}
			}
			springFont.IsLoadingLanguageFont = false;
		});
		task.Start();
	}
}
