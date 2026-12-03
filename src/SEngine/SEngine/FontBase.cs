using System.Collections.Generic;
using SEngine.Localization;

namespace SEngine;

public class FontBase
{
	public CharSet CharacterSet;

	public bool isLoaded;

	public int startIndex;

	public int endIndex;

	public string TextureFileName;

	public virtual void CreateFontSet(Dictionary<char, SpringFontCharacter> FontDictionary)
	{
	}

	public override bool Equals(object obj)
	{
		if (obj is FontBase)
		{
			return this == (FontBase)obj;
		}
		return false;
	}

	public static bool operator ==(FontBase curr, FontBase other)
	{
		if (curr.startIndex == other.startIndex && curr.endIndex == other.endIndex)
		{
			return curr.CharacterSet == other.CharacterSet;
		}
		return false;
	}

	public static bool operator !=(FontBase curr, FontBase other)
	{
		return !(curr == other);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public CharSet GetCharSet()
	{
		return CharacterSet;
	}

	public static CharSet GetCharSetFromLanguage(Language lang)
	{
		return lang switch
		{
			Language.Chinese_Simplified => CharSet.English | CharSet.CJK, 
			Language.Chinese_Traditional => CharSet.English | CharSet.CJK, 
			Language.Japanese => CharSet.English | CharSet.CJK | CharSet.Hiragana, 
			Language.English => CharSet.English, 
			Language.French => CharSet.English | CharSet.ExtendedLatin, 
			Language.Spanish => CharSet.English | CharSet.ExtendedLatin, 
			Language.Russian => CharSet.Russian, 
			Language.Italian => CharSet.English | CharSet.ExtendedLatin, 
			Language.German => CharSet.English | CharSet.ExtendedLatin, 
			Language.Korean => CharSet.English | CharSet.CJK, 
			Language.Portuguese => CharSet.English | CharSet.ExtendedLatin, 
			Language.Vietnamese => CharSet.English | CharSet.ExtendedLatin, 
			_ => CharSet.English, 
		};
	}

	public static bool SharesCharSet(CharSet mainSet, CharSet charSet)
	{
		return (mainSet & charSet) != 0;
	}

	public bool IsCharacterInThisClass(char inCharacter)
	{
		if (inCharacter >= startIndex)
		{
			return inCharacter <= endIndex;
		}
		return false;
	}
}
