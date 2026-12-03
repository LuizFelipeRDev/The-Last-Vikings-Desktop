using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace SEngine;

public class SpringFont
{
	public List<FontBase> fonts;

	public bool IsLoadingLanguageFont;

	public Dictionary<char, SpringFontCharacter> SpringFontDictionary;

	public SpringFont()
	{
		fonts = new List<FontBase>();
		SpringFontDictionary = new Dictionary<char, SpringFontCharacter>();
	}

	public Vector2 MeasureString(string text)
	{
		return SpringFontUtil.MeasureString(text, this);
	}

	public void AddFontBase(FontBase font)
	{
		if (!fonts.Contains(font))
		{
			fonts.Add(font);
		}
	}
}
