using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Font;
using TinyNiceVikings.GenericUI.UIData;

namespace TinyNiceVikings.GenericUI;

internal class UITiledFramebox : GameObject
{
	public enum STYLE
	{
		STANDARD
	}

	public string title = "";

	private UITiledFrameBoxStyle style;

	private Vector2Int dim;

	private List<UIIconAndLabel> iconLabels;

	private bool SkipScreenRatioMultiplier;

	public UITiledFramebox(int tilesAcross, int tilesDown, float _scale, STYLE _styleType = STYLE.STANDARD)
	{
		title = " ";
		style = UITiledFrameboxData.GetFrameStyle(_styleType);
		dim = new Vector2Int(tilesAcross, tilesDown);
		scale = _scale;
		iconLabels = new List<UIIconAndLabel>();
		SkipScreenRatioMultiplier = false;
	}

	public void SetScreenRatioToSmallerVertically()
	{
		if (!SkipScreenRatioMultiplier)
		{
			SkipScreenRatioMultiplier = true;
			vLocation.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
	}

	public UITiledFramebox(float width, int tilesDown, float _scale, STYLE _styleType = STYLE.STANDARD)
	{
		scale = _scale;
		float num = 32f * scale;
		width += num;
		int x = (int)Math.Ceiling(width / num);
		style = UITiledFrameboxData.GetFrameStyle(_styleType);
		dim = new Vector2Int(x, tilesDown);
		iconLabels = new List<UIIconAndLabel>();
	}

	public void AddIconLabels(UIIconAndLabel label)
	{
		iconLabels.Add(label);
	}

	private void HelperDrawFunc(Vector2 currPos, Rectangle rect, SpriteBatch pointspritebatch, Vector2 Offset, float YMult)
	{
		Draw(pointspritebatch, style.texture, currPos + Offset, new Vector2(scale, scale * YMult), 0f, rect, 1f, Color.White);
	}

	private void HelperDrawFunc(Vector2 currPos, Rectangle rect, SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, style.texture, currPos + Offset, scale, 0f, DrawInToRectangle: true, rect, 1f, Color.White);
	}

	public void DrawFramebox(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		float num = Sengine.ScreenRatioUpwardsMultiplier.Y;
		if (SkipScreenRatioMultiplier)
		{
			num = 1f;
		}
		int num2 = dim.X - 2;
		int num3 = dim.Y - 2;
		float num4 = (float)style.center.Width * scale;
		Vector2 topLeftScreenPos = GetTopLeftScreenPos();
		Vector2 currPos = new Vector2((int)topLeftScreenPos.X, (int)topLeftScreenPos.Y);
		HelperDrawFunc(currPos, style.topleft, pointspritebatch, Offset);
		currPos.X += num4;
		for (int i = 0; i < num2; i++)
		{
			HelperDrawFunc(currPos, style.top, pointspritebatch, Offset);
			currPos.X += num4;
		}
		HelperDrawFunc(currPos, style.topright, pointspritebatch, Offset);
		currPos.Y += num4 * num;
		currPos.X = (int)topLeftScreenPos.X;
		for (int j = 0; j < num3; j++)
		{
			HelperDrawFunc(currPos, style.centerleft, pointspritebatch, Offset, num);
			currPos.X += num4;
			for (int k = 0; k < num2; k++)
			{
				HelperDrawFunc(currPos, style.center, pointspritebatch, Offset, num);
				currPos.X += num4;
			}
			HelperDrawFunc(currPos, style.centerright, pointspritebatch, Offset, num);
			currPos.Y += num4 * num;
			currPos.X = (int)topLeftScreenPos.X;
		}
		if (SkipScreenRatioMultiplier)
		{
			currPos.Y -= (float)style.bottomcenter.Height * Sengine.ScreenRatioUpwardsMultiplier.Y * 0.75f;
		}
		currPos.X = (int)topLeftScreenPos.X;
		HelperDrawFunc(currPos, style.bottomleft, pointspritebatch, Offset);
		currPos.X += num4;
		for (int l = 0; l < num2; l++)
		{
			HelperDrawFunc(currPos, style.bottomcenter, pointspritebatch, Offset);
			currPos.X += num4;
		}
		HelperDrawFunc(currPos, style.bottomright, pointspritebatch, Offset);
		Vector2 vector = GetBottomRightScreenPos() + new Vector2(-190f, -55f * num);
		foreach (UIIconAndLabel iconLabel in iconLabels)
		{
			iconLabel.vLocation = vector;
			iconLabel.DrawIconAndLabel(pointspritebatch, Offset);
			vector.X -= iconLabel.Width + 8f;
		}
		TextFunctions.DrawJustifiedText(Location: new Vector2(Sengine.ReferenceScreenRes.X * 0.5f, topLeftScreenPos.Y + 24f * Sengine.ScreenRatioUpwardsMultiplier.Y), stringToDraw: title, scale: scale * 2f * FontHolder.PixelFontScaleMod, clr: new Color(78, 55, 39), Alpha: 1f, SpringFontDictionary: AssetContainer.PixelFont, spritebatch: pointspritebatch);
	}

	public void GetCorners(out Vector2 topLeft, out Vector2 bottomright)
	{
		topLeft = GetTopLeftScreenPos();
		bottomright = topLeft;
		bottomright.X += GetTotalWidth();
		bottomright.Y += GetTotalHeight();
	}

	public Vector2 GetTopScreenPos()
	{
		Vector2 result = vLocation;
		float num = (float)dim.Y * scale;
		result.Y -= GetTotalHeight() * 0.5f;
		return result;
	}

	public Vector2 GetTopLeftScreenPos()
	{
		Vector2 vector = default(Vector2);
		float num = (float)dim.X * scale;
		vector = vLocation;
		vector.X -= GetTotalWidth() * 0.5f;
		float num2 = (float)dim.Y * scale;
		vector.Y -= GetTotalHeight() * 0.5f;
		return vector;
	}

	public Vector2 GetBottomRightScreenPos()
	{
		return GetTopLeftScreenPos() + new Vector2(GetTotalWidth(), GetTotalHeight());
	}

	public float GetTotalWidth()
	{
		int num = dim.X - 2;
		float num2 = scale * (float)style.topleft.Width;
		float num3 = scale * (float)style.top.Width;
		float num4 = scale * (float)style.topright.Width;
		float num5 = num2 + num4;
		for (int i = 0; i < num; i++)
		{
			num5 += num3;
		}
		return num5;
	}

	public float GetTotalHeight()
	{
		int num = dim.Y - 2;
		float num2 = scale * (float)style.topleft.Height;
		float num3 = scale * (float)style.top.Height;
		float num4 = scale * (float)style.topright.Height;
		float num5 = num2 + num4;
		for (int i = 0; i < num; i++)
		{
			num5 += num3;
		}
		return num5 * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}
}
