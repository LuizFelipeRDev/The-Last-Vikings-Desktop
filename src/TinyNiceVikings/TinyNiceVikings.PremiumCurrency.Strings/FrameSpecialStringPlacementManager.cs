using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.PremiumCurrency.Layout;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.PremiumCurrency.Strings;

internal class FrameSpecialStringPlacementManager
{
	public enum ALIGNMENT
	{
		CENTER,
		LEFT
	}

	private float framedMessageOffsetX = 60f;

	private float framedMessageOffsetY = 62f;

	private const float offsetInterval = 22f;

	private List<SpecialString> stringList;

	private BaseLayout layoutRef;

	private ALIGNMENT alignment;

	public FrameSpecialStringPlacementManager(List<SpecialString> strings, BaseLayout layout, ALIGNMENT _alignment, float _topPadding = 0f, float _leftPadding = 0f)
	{
		stringList = strings;
		layoutRef = layout;
		alignment = _alignment;
		framedMessageOffsetY += _topPadding;
		framedMessageOffsetX += _leftPadding;
	}

	public FrameSpecialStringPlacementManager(string[] strings, BaseLayout layout, ALIGNMENT _alignment, float _topPadding = 0f, float _leftPadding = 0f)
	{
		stringList = SpecialStringUtil.ConvertNormalStringsToSpecialStrings(strings, CommonData.FrameTextOrangeColor, "left");
		layoutRef = layout;
		alignment = _alignment;
		framedMessageOffsetY += _topPadding;
		framedMessageOffsetX += _leftPadding;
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
		Vector2 offset = Vector2.Zero;
		if (alignment == ALIGNMENT.CENTER)
		{
			offset = layoutRef.frameBox.GetTopScreenPos();
		}
		else if (alignment == ALIGNMENT.LEFT)
		{
			offset = layoutRef.frameBox.GetTopLeftScreenPos();
			offset.X += framedMessageOffsetX;
		}
		offset.Y += framedMessageOffsetY * Sengine.ScreenRatioUpwardsMultiplier.Y;
		foreach (SpecialString @string in stringList)
		{
			float num = @string.Height - 27f;
			offset.Y += num / 2f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			@string.DrawString(pointspritebatch, offset);
			offset.Y += (22f + num / 2f) * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
	}
}
