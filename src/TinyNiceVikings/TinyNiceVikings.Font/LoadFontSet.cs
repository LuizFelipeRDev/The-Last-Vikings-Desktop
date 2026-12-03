using Microsoft.Xna.Framework.Content;
using SEngine;
using SEngine.Localization;

namespace TinyNiceVikings.Font;

internal class LoadFontSet
{
	public enum FontType
	{
		RevisedPixelFont,
		PixelFont,
		OCRAExtended,
		Outlined,
		Count,
		None
	}

	internal static void LoadAndGenLanguages(ContentManager contentManager)
	{
	}

	internal static void LoadLanguage(Language language, bool useThreading = false)
	{
		FontLoader.LoadLanguage(Language.English, AssetContainer.RevisedPixelFont, useThreading);
		FontLoader.LoadLanguage(Language.English, AssetContainer.PixelFont, useThreading);
		FontLoader.LoadLanguage(Language.English, AssetContainer.GameFont, useThreading);
		FontLoader.LoadLanguage(Language.English, AssetContainer.OutlinedFont, useThreading);
		if (language != Language.English)
		{
			FontLoader.LoadLanguage(language, AssetContainer.RevisedPixelFont, useThreading);
		}
	}

	internal static void AddFonts(SpringFont springFont, FontType type)
	{
		switch (type)
		{
		case FontType.RevisedPixelFont:
		{
			FontSet_RevisedPixelFont_English font5 = new FontSet_RevisedPixelFont_English();
			springFont.AddFontBase(font5);
			FontSet_Hiragana_Hiragana font6 = new FontSet_Hiragana_Hiragana();
			springFont.AddFontBase(font6);
			LoadCJKCharacters(springFont);
			LoadRussianCharacters(springFont);
			break;
		}
		case FontType.PixelFont:
		{
			FontSet_PixelFont_English font3 = new FontSet_PixelFont_English();
			springFont.AddFontBase(font3);
			FontSet_Hiragana_Hiragana font4 = new FontSet_Hiragana_Hiragana();
			springFont.AddFontBase(font4);
			LoadCJKCharacters(springFont);
			LoadRussianCharacters(springFont);
			break;
		}
		case FontType.OCRAExtended:
		{
			FontSet_OCRAExtended_English font2 = new FontSet_OCRAExtended_English();
			springFont.AddFontBase(font2);
			break;
		}
		case FontType.Outlined:
		{
			FontSet_Outlined_English font = new FontSet_Outlined_English();
			springFont.AddFontBase(font);
			break;
		}
		}
	}

	internal static void LoadCJKCharacters(SpringFont springFont)
	{
		FontSet_JapanesePunctuation_CJK font = new FontSet_JapanesePunctuation_CJK();
		springFont.AddFontBase(font);
		FontSet_JapaneseRoman_CJK font2 = new FontSet_JapaneseRoman_CJK();
		springFont.AddFontBase(font2);
		FontSet_Kanji_CJK_01 font3 = new FontSet_Kanji_CJK_01();
		springFont.AddFontBase(font3);
		FontSet_Kanji_CJK_02 font4 = new FontSet_Kanji_CJK_02();
		springFont.AddFontBase(font4);
		FontSet_Kanji_CJK_03 font5 = new FontSet_Kanji_CJK_03();
		springFont.AddFontBase(font5);
		FontSet_Kanji_CJK_04 font6 = new FontSet_Kanji_CJK_04();
		springFont.AddFontBase(font6);
		FontSet_Kanji_CJK_05 font7 = new FontSet_Kanji_CJK_05();
		springFont.AddFontBase(font7);
		FontSet_Kanji_CJK_06 font8 = new FontSet_Kanji_CJK_06();
		springFont.AddFontBase(font8);
		FontSet_Kanji_CJK_07 font9 = new FontSet_Kanji_CJK_07();
		springFont.AddFontBase(font9);
		FontSet_Kanji_CJK_08 font10 = new FontSet_Kanji_CJK_08();
		springFont.AddFontBase(font10);
	}

	internal static void LoadRussianCharacters(SpringFont springFont)
	{
		FontSet_RussianWide_Russian font = new FontSet_RussianWide_Russian();
		springFont.AddFontBase(font);
	}

	internal static bool CheckIfLanguageLocalized(Language lang)
	{
		return lang switch
		{
			Language.English => true, 
			Language.Japanese => true, 
			Language.Russian => true, 
			_ => false, 
		};
	}

	internal static void LoadEnglish()
	{
		if (!AssetContainer.LoadedFonts[0])
		{
			FontLoader.LoadLanguage(Language.English, AssetContainer.RevisedPixelFont);
			AssetContainer.LoadedFonts[0] = true;
		}
	}

	internal static void LoadJapanese()
	{
		if (!AssetContainer.LoadedFonts[7])
		{
			AssetContainer.LoadedFonts[7] = true;
		}
	}
}
