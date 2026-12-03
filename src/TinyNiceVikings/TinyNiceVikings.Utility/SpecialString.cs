using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Icons;
using TinyNiceVikings.PremiumCurrency.Layout;

namespace TinyNiceVikings.Utility;

internal class SpecialString : GameObject
{
	private List<SpecialStringToken> tokens;

	private string alignment = "left";

	private float totalWidth = 0f;

	private Color defaultColor;

	public float Alpha
	{
		set
		{
			foreach (SpecialStringToken token in tokens)
			{
				token.alpha = value;
			}
		}
	}

	public float Height
	{
		get
		{
			float num = 0f;
			foreach (SpecialStringToken token in tokens)
			{
				num = ((num < token.height) ? token.height : num);
			}
			return num;
		}
	}

	public SpecialString(string formattedString, string _alignment, Color _defaultColor, params IconData.SPRITE[] icons)
	{
		scale = AssetContainer.TextBoxTextSize;
		alignment = _alignment;
		defaultColor = _defaultColor;
		tokens = new List<SpecialStringToken>();
		if (!string.IsNullOrEmpty(formattedString))
		{
			ParseFormattedString(formattedString, icons);
		}
	}

	public SpecialStringToken GetTokenByIndex(int index)
	{
		return tokens[index];
	}

	private void ParseFormattedString(string formattedString, params IconData.SPRITE[] icons)
	{
		string[] array = formattedString.Split(new string[1] { "[COLOR]" }, StringSplitOptions.RemoveEmptyEntries);
		int num = 0;
		Color color = defaultColor;
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = text;
			if (text.StartsWith("0x"))
			{
				uint rgb = uint.Parse(text.Substring(2, 6), NumberStyles.HexNumber);
				try
				{
					color = UtilityFunction.ConvertFromRGB(rgb);
				}
				catch (Exception)
				{
				}
				text2 = text.Substring(8);
			}
			float num2 = SpringFontUtil.MeasureString("X", CommonData.FrameTextFont).X * scale;
			int num3 = UtilityFunction.CountStringOccurrences(text2, "[ICON]");
			string[] array3 = text2.Split(new string[1] { "[ICON]" }, StringSplitOptions.RemoveEmptyEntries);
			string[] array4 = array3;
			foreach (string stringObj in array4)
			{
				SpecialStringToken specialStringToken = new SpecialStringToken();
				specialStringToken.color = color;
				SpringFont frameTextFont = CommonData.FrameTextFont;
				specialStringToken.stringObj = stringObj;
				Vector2 vector = SpringFontUtil.MeasureString(specialStringToken.stringObj, frameTextFont);
				specialStringToken.width = vector.X * scale;
				specialStringToken.height = vector.Y * scale;
				tokens.Add(specialStringToken);
				totalWidth += specialStringToken.width;
				if (num3 > 0)
				{
					SpecialStringToken specialStringToken2 = new SpecialStringToken();
					specialStringToken2.icon = new GameObject();
					specialStringToken2.icon.scale = scale;
					specialStringToken2.icon.DrawRect = IconData.GetRectange(icons[num]);
					specialStringToken2.iconType = icons[num];
					specialStringToken2.icon.DrawOrigin.Y = specialStringToken2.icon.DrawRect.Height / 2;
					specialStringToken2.icon.DrawOrigin.X = 0f;
					specialStringToken2.icon.vLocation.Y = num2 / 2f;
					specialStringToken2.width = (float)specialStringToken2.icon.DrawRect.Width * scale;
					specialStringToken2.height = (float)specialStringToken2.icon.DrawRect.Height * scale;
					tokens.Add(specialStringToken2);
					num3--;
					num++;
					totalWidth += specialStringToken2.width;
				}
			}
		}
	}

	public void DrawString(SpriteBatch pointspritebatch, Vector2 offset)
	{
		Vector2 vector = new Vector2(0f, 0f);
		if (alignment == "center")
		{
			vector.X = (0f - totalWidth) / 2f;
		}
		Vector2 zero = Vector2.Zero;
		foreach (SpecialStringToken token in tokens)
		{
			if (token.icon == null)
			{
				SpringFont frameTextFont = CommonData.FrameTextFont;
				TextFunctions.DrawTextWithDropShadow(token.stringObj, scale, vLocation + offset + zero + vector, token.color, token.alpha, frameTextFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
			}
			else
			{
				token.icon.fAlpha = token.alpha;
				token.icon.Draw(pointspritebatch, IconData.GetTexture(token.iconType), vLocation + offset + zero + vector);
			}
			zero.X += token.width;
		}
	}
}
