using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.PremiumCurrency.Layout;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

internal class StringStacker
{
	public enum ALIGNMENT
	{
		CENTER,
		LEFT
	}

	private const float offsetInterval = 22f;

	private List<string> stringList;

	private ALIGNMENT alignment;

	public Vector2 vLocation = Vector2.Zero;

	public StringStacker(List<string> strings, ALIGNMENT _alignment)
	{
		stringList = strings;
		alignment = _alignment;
	}

	public float GetStringPosYByIndex(int stringIndex)
	{
		float num = 0f;
		for (int i = 0; i < stringIndex; i++)
		{
			num += 22f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		return num;
	}

	public void DrawStrings(SpriteBatch pointspritebatch, Vector2 offset)
	{
		Vector2 location = vLocation + offset;
		foreach (string @string in stringList)
		{
			if (alignment == ALIGNMENT.CENTER)
			{
				TextFunctions.DrawJustifiedText(@string, SceneData.PixelScale, location, CommonData.FrameTextColor, 1f, CommonData.FrameTextFont, pointspritebatch);
			}
			else if (alignment == ALIGNMENT.LEFT)
			{
				TextFunctions.DrawTextWithDropShadow(@string, SceneData.PixelScale, location, CommonData.FrameTextColor, 1f, CommonData.FrameTextFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
			}
			location.Y += 22f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
	}
}
