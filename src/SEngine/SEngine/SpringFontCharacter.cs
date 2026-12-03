using System;
using Microsoft.Xna.Framework;

namespace SEngine;

public class SpringFontCharacter
{
	public char Character;

	public float LeftSpacing;

	public float RightSpacing;

	public float ScaleMultiplier;

	public float BottomPadding;

	public Rectangle DrawRect { get; private set; }

	public SpringFontCharacter(char _Character, Rectangle _DrawRect, float _ScaleMultiplier, float _LeftSpacing = 0f, float _RightSpacing = 0f, float _BottomPadding = 0f)
	{
		Character = _Character;
		DrawRect = _DrawRect;
		ScaleMultiplier = _ScaleMultiplier;
		LeftSpacing = _LeftSpacing;
		RightSpacing = _RightSpacing;
		BottomPadding = _BottomPadding;
	}

	[Obsolete("Use the new generator to generate new FontSet that uses lesser memory")]
	public SpringFontCharacter(char _Character, string src, Rectangle _DrawRect, CharSet charset, float _ScaleMultiplier, float _LeftSpacing = 0f, float _RightSpacing = 0f, float _BottomPadding = 0f)
	{
		Character = _Character;
		DrawRect = _DrawRect;
		ScaleMultiplier = _ScaleMultiplier;
		LeftSpacing = _LeftSpacing;
		RightSpacing = _RightSpacing;
		BottomPadding = _BottomPadding;
	}
}
