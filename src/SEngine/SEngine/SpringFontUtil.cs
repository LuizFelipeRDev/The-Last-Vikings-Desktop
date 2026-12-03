using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine;

public static class SpringFontUtil
{
	private class CharComparer : IEqualityComparer<char>
	{
		public static CharComparer Default = new CharComparer();

		public bool Equals(char x, char y)
		{
			return x == y;
		}

		public int GetHashCode(char b)
		{
			return (int)(b | ((uint)b << 16));
		}
	}

	private static float LineSpacing;

	public static bool NeedToReloadDictionary;

	public static Dictionary<string, Texture2D> FontTexture;

	internal static ContentManager refContentManager;

	public static void Init(ref ContentManager ref_ContentManager)
	{
		FontTexture = new Dictionary<string, Texture2D>();
		LineSpacing = 0f;
		refContentManager = ref_ContentManager;
	}

	internal static Texture2D GetLanguageTexture(SpringFont font, char c)
	{
		string textureFileName = FontLoader.GetTextureFileName(font, c);
		if (!FontTexture.ContainsKey(textureFileName))
		{
			Texture2D value = refContentManager.Load<Texture2D>(textureFileName);
			FontTexture.Add(textureFileName, value);
		}
		return FontTexture[textureFileName];
	}

	public static void LoadLanguageOnCharacter(SpringFont springFont, string characters, bool useThreading = true)
	{
		if (!springFont.IsLoadingLanguageFont)
		{
			springFont.IsLoadingLanguageFont = true;
			FontLoader.LoadLanguageOnCharacter(springFont, characters, useThreading);
		}
	}

	public static Vector2 MeasureString(string text, SpringFont springFont)
	{
		if (NeedToReloadDictionary)
		{
			return Vector2.Zero;
		}
		if (text.Length == 0)
		{
			return Vector2.Zero;
		}
		Vector2 zero = Vector2.Zero;
		Vector2 zero2 = Vector2.Zero;
		int num = 0;
		float num2 = 0f;
		float num3 = 0f;
		bool flag = false;
		bool flag2 = true;
		SpringFontCharacter value = null;
		foreach (char c in text)
		{
			switch (c)
			{
			case '\r':
				flag = false;
				continue;
			case '\n':
				num++;
				num3 = LineSpacing;
				zero2.X = 0f;
				zero2.Y = LineSpacing * (float)num;
				flag = false;
				flag2 = true;
				continue;
			}
			if (flag)
			{
				if (flag2)
				{
					zero2.X += Math.Max(zero2.X + Math.Abs(value.LeftSpacing), 0f);
					flag2 = false;
				}
				else
				{
					zero2.X += value.LeftSpacing;
				}
				zero2.X += ((float)value.DrawRect.Width + value.RightSpacing) * value.ScaleMultiplier;
			}
			flag = springFont.SpringFontDictionary.TryGetValue(c, out value);
			if (!flag)
			{
				LoadLanguageOnCharacter(springFont, text);
				springFont.SpringFontDictionary.TryGetValue('*', out value);
				flag = true;
			}
			float x = zero2.X;
			if (x > num2)
			{
				num2 = x;
			}
			if ((float)value.DrawRect.Height * value.ScaleMultiplier - value.BottomPadding > num3)
			{
				num3 = (float)value.DrawRect.Height * value.ScaleMultiplier - value.BottomPadding;
			}
		}
		zero.X = num2 + ((float)value.DrawRect.Width + value.RightSpacing) * value.ScaleMultiplier;
		zero.Y = (float)num * LineSpacing + num3;
		return zero;
	}

	public static void DrawString(SpriteBatch spriteBatch, SpringFont springFont, string text, Vector2 position, Color color, float rotation, Vector2 origin, float scaleVal, SpriteEffects effects, float depth)
	{
		if (NeedToReloadDictionary || text.Length == 0)
		{
			return;
		}
		Vector2 vector = new Vector2(scaleVal, scaleVal);
		Vector2 zero = Vector2.Zero;
		Matrix matrix = Matrix.Identity;
		if (rotation == 0f)
		{
			matrix.M11 = vector.X;
			matrix.M22 = vector.Y;
			matrix.M41 = (zero.X - origin.X) * matrix.M11 + position.X;
			matrix.M42 = (zero.Y - origin.Y) * matrix.M22 + position.Y;
		}
		else
		{
			float num = (float)Math.Cos(rotation);
			float num2 = (float)Math.Sin(rotation);
			matrix.M11 = vector.X * num;
			matrix.M12 = vector.X * num2;
			matrix.M21 = vector.Y * (0f - num2);
			matrix.M22 = vector.Y * num;
			matrix.M41 = (zero.X - origin.X) * matrix.M11 + (zero.Y - origin.Y) * matrix.M21 + position.X;
			matrix.M42 = (zero.X - origin.X) * matrix.M12 + (zero.Y - origin.Y) * matrix.M22 + position.Y;
		}
		bool flag = false;
		bool flag2 = true;
		Vector2 zero2 = Vector2.Zero;
		SpringFontCharacter value = null;
		foreach (char c in text)
		{
			switch (c)
			{
			case '\r':
				flag = false;
				continue;
			case '\n':
				zero2.X = 0f;
				zero2.Y += LineSpacing;
				flag = false;
				flag2 = true;
				continue;
			}
			if (flag)
			{
				if (flag2)
				{
					zero2.X += Math.Max(zero2.X + Math.Abs(value.LeftSpacing), 0f);
					flag2 = false;
				}
				else
				{
					zero2.X += value.LeftSpacing;
				}
				zero2.X += ((float)value.DrawRect.Width + value.RightSpacing) * value.ScaleMultiplier;
			}
			flag = springFont.SpringFontDictionary.TryGetValue(c, out value);
			if (!flag)
			{
				LoadLanguageOnCharacter(springFont, text);
				springFont.SpringFontDictionary.TryGetValue('*', out value);
				flag = true;
			}
			zero2.Y = 0f - value.BottomPadding;
			Vector2 position2 = zero2;
			Vector2.Transform(ref position2, ref matrix, out position2);
			int x = (int)Math.Round(position2.X);
			int y = (int)Math.Round(position2.Y);
			int width = (int)((float)value.DrawRect.Width * vector.X * value.ScaleMultiplier);
			int height = (int)((float)value.DrawRect.Height * vector.Y * value.ScaleMultiplier);
			spriteBatch.Draw(destinationRectangle: new Rectangle(x, y, width, height), texture: GetLanguageTexture(springFont, value.Character), sourceRectangle: value.DrawRect, color: color, rotation: rotation, origin: Vector2.Zero, effects: effects, layerDepth: 0f);
		}
	}
}
