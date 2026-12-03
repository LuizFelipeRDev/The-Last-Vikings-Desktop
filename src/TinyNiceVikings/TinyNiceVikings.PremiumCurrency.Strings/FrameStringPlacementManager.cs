using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.PremiumCurrency.Layout;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.PremiumCurrency.Strings;

internal class FrameStringPlacementManager
{
	public enum ALIGNMENT
	{
		CENTER,
		LEFT
	}

	private float framedMessageOffsetX = 60f;

	private float framedMessageOffsetY = 72.5f;

	private const float offsetInterval = 22f;

	private List<string> stringList;

	private BaseLayout layoutRef;

	private ALIGNMENT alignment;

	public Color textColor;

	public FrameStringPlacementManager(List<string> strings, BaseLayout layout, ALIGNMENT _alignment, float _topPadding = 0f, float _leftPadding = 0f)
	{
		stringList = strings;
		layoutRef = layout;
		alignment = _alignment;
		framedMessageOffsetY += _topPadding;
		framedMessageOffsetX += _leftPadding;
		textColor = CommonData.FrameTextColor;
	}

	public float GetStringPosYByIndex(int stringIndex)
	{
		float y = layoutRef.frameBox.GetTopScreenPos().Y;
		y += framedMessageOffsetY * Sengine.ScreenRatioUpwardsMultiplier.Y;
		for (int i = 0; i < stringIndex; i++)
		{
			y += 22f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		return y;
	}

	public void DrawStrings(SpriteBatch pointspritebatch)
	{
		Vector2 location = Vector2.Zero;
		if (alignment == ALIGNMENT.CENTER)
		{
			location = layoutRef.frameBox.GetTopScreenPos();
		}
		else if (alignment == ALIGNMENT.LEFT)
		{
			location = layoutRef.frameBox.GetTopLeftScreenPos();
			location.X += framedMessageOffsetX;
		}
		location.Y += framedMessageOffsetY * Sengine.ScreenRatioUpwardsMultiplier.Y;
		foreach (string @string in stringList)
		{
			if (alignment == ALIGNMENT.CENTER)
			{
				TextFunctions.DrawJustifiedText(@string, SceneData.PixelScale, location, textColor, 1f, CommonData.FrameTextFont, pointspritebatch);
			}
			else if (alignment == ALIGNMENT.LEFT)
			{
				TextFunctions.DrawTextWithDropShadow(@string, SceneData.PixelScale, location, textColor, 1f, CommonData.FrameTextFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
			}
			location.Y += 22f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
	}
}
