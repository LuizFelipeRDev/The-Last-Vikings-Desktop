using Microsoft.Xna.Framework.Content;
using SEngine;
using SEngine.Localization;

namespace TinyNiceVikings.Font;

internal class FontHolder
{
	internal static float PixelFontScaleMod = 1f;

	internal static void LoadLanguageModifiers(Language lang)
	{
		switch (lang)
		{
		case Language.Japanese:
			PixelFontScaleMod = 0.75f;
			break;
		case Language.Russian:
			PixelFontScaleMod = 0.7f;
			break;
		default:
			PixelFontScaleMod = 1f;
			break;
		}
	}

	internal static void InitializeFonts(ContentManager contentManager, Language lang)
	{
		SpringFontUtil.Init(ref contentManager);
		AssetContainer.RevisedPixelFont = new SpringFont();
		AssetContainer.PixelFont = new SpringFont();
		AssetContainer.GameFont = new SpringFont();
		AssetContainer.OutlinedFont = new SpringFont();
		LoadFontSet.AddFonts(AssetContainer.RevisedPixelFont, LoadFontSet.FontType.RevisedPixelFont);
		LoadFontSet.AddFonts(AssetContainer.PixelFont, LoadFontSet.FontType.PixelFont);
		LoadFontSet.AddFonts(AssetContainer.GameFont, LoadFontSet.FontType.OCRAExtended);
		LoadFontSet.AddFonts(AssetContainer.OutlinedFont, LoadFontSet.FontType.Outlined);
		LoadFontSet.LoadLanguage(lang);
	}
}
