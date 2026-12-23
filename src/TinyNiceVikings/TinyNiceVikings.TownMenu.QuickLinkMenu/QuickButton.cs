using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.QuickLinkMenu;

internal class QuickButton
{
	private static GameObject LeftEnd;

	private static GameObject RightEnd;

	private static GameObject StretchyBit;

	/// <summary>Shared pulse timer so every focused entry breathes like the
	/// gold lock-in reticle used on the town and panel screens.</summary>
	private static float FocusPulseTimer;

	private const int FocusReticlePadding = 8;

	private const int FocusReticleThickness = 4;

	private Vector2 StretchyBitScale;

	private Vector2 EndLocation;

	public Vector2 vLocation;

	private string TextName;

	private GameObject TextObject;

	private bool Focused;

	public QuickButton(float Width, string TextToWrite)
	{
		if (LeftEnd == null)
		{
			LeftEnd = new GameObject();
			LeftEnd.DrawRect = new Rectangle(78, 715, 3, 18);
			LeftEnd.SetDrawOriginToCentre();
			LeftEnd.DrawOrigin.X = 1f;
			LeftEnd.scale = 3f;
			RightEnd = new GameObject();
			RightEnd.DrawRect = new Rectangle(104, 715, 3, 18);
			RightEnd.SetDrawOriginToCentre();
			RightEnd.DrawOrigin.X = 2f;
			RightEnd.scale = LeftEnd.scale;
			StretchyBit = new GameObject();
			StretchyBit.DrawRect = new Rectangle(83, 715, 1, 18);
			StretchyBit.SetDrawOriginToCentre();
		}
		TextName = TextToWrite;
		EndLocation = new Vector2(Width * 0.5f - LeftEnd.scale * 1f, 0f);
		EndLocation *= -1f;
		StretchyBitScale = new Vector2(Width - 1f, LeftEnd.scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TextObject = new GameObject();
		TextObject.SetAllColours(ColourData.GoldTextColour);
		TextObject.scale = AssetContainer.TextBoxTextSize;
	}

	public void SetFocused(bool focused)
	{
		Focused = focused;
	}

	/// <summary>Advances the lock-in reticle pulse; called once per menu update.</summary>
	internal static void AdvanceFocusPulse(float DeltaTime)
	{
		FocusPulseTimer += Math.Min(DeltaTime, 0.1f);
	}

	public bool UpdateQuickButton(Player player, Vector2 Offset)
	{
		bool result = false;
		if (Offset.X == 0f && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, 1f, StretchyBitScale.X, (float)LeftEnd.DrawRect.Height * LeftEnd.scale, player.player.touchinput.MultiTouchTapArray[0]);
		}
		return result;
	}

	public void DrawQuickButton(SpriteBatch pointspritebatch, Vector2 Position)
	{
		StretchyBit.Draw(pointspritebatch, AssetContainer.UISheet, Position + vLocation, StretchyBitScale);
		LeftEnd.Draw(pointspritebatch, AssetContainer.UISheet, Position + EndLocation + vLocation);
		RightEnd.Draw(pointspritebatch, AssetContainer.UISheet, Position + vLocation - EndLocation);
		Color textColour = (Focused ? new Color(ColourData.BrightGoldTextColour.X, ColourData.BrightGoldTextColour.Y, ColourData.BrightGoldTextColour.Z) : TextObject.GetColour());
		TextFunctions.DrawJustifiedText(TextName, TextObject.scale, Position + vLocation, textColour, TextObject.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		if (Focused)
		{
			DrawFocusReticle(pointspritebatch, Position + vLocation);
		}
	}

	/// <summary>
	/// Draws the same gold corner-bracket lock-in used by the town focus and
	/// the panel focus, around this entry's bar.
	/// </summary>
	private void DrawFocusReticle(SpriteBatch pointspritebatch, Vector2 centreReference)
	{
		float halfWidth = StretchyBitScale.X * 0.5f + FocusReticlePadding;
		float halfHeight = (float)LeftEnd.DrawRect.Height * LeftEnd.scale * 0.5f + FocusReticlePadding;
		Vector2 topLeftReference = centreReference - new Vector2(halfWidth, halfHeight);
		Vector2 bottomRightReference = centreReference + new Vector2(halfWidth, halfHeight);
		Vector2 topLeft = RenderMath.Reposition(topLeftReference);
		Vector2 bottomRight = RenderMath.Reposition(bottomRightReference);
		int left = Math.Max((int)topLeft.X, 8);
		int top = Math.Max((int)topLeft.Y, 8);
		int right = Math.Min((int)bottomRight.X, (int)SEngine.Game1.ScreenResolution.X - 8);
		int bottom = Math.Min((int)bottomRight.Y, (int)SEngine.Game1.ScreenResolution.Y - 8);
		if (right <= left || bottom <= top)
		{
			return;
		}
		float pulse = 0.72f + 0.28f * (float)Math.Sin(FocusPulseTimer * 6f);
		Color color = new Color(ColourData.BrightGoldTextColour.X, ColourData.BrightGoldTextColour.Y, ColourData.BrightGoldTextColour.Z) * pulse;
		int corner = Math.Clamp(Math.Min(right - left, bottom - top) / 4, 14, 70);
		DrawSolidRect(pointspritebatch, new Rectangle(left, top, corner, FocusReticleThickness), color);
		DrawSolidRect(pointspritebatch, new Rectangle(left, top, FocusReticleThickness, corner), color);
		DrawSolidRect(pointspritebatch, new Rectangle(right - corner, top, corner, FocusReticleThickness), color);
		DrawSolidRect(pointspritebatch, new Rectangle(right - FocusReticleThickness, top, FocusReticleThickness, corner), color);
		DrawSolidRect(pointspritebatch, new Rectangle(left, bottom - FocusReticleThickness, corner, FocusReticleThickness), color);
		DrawSolidRect(pointspritebatch, new Rectangle(left, bottom - corner, FocusReticleThickness, corner), color);
		DrawSolidRect(pointspritebatch, new Rectangle(right - corner, bottom - FocusReticleThickness, corner, FocusReticleThickness), color);
		DrawSolidRect(pointspritebatch, new Rectangle(right - FocusReticleThickness, bottom - corner, FocusReticleThickness, corner), color);
	}

	private static void DrawSolidRect(SpriteBatch pointspritebatch, Rectangle rectangle, Color color)
	{
		if (rectangle.Width > 0 && rectangle.Height > 0)
		{
			pointspritebatch.Draw(AssetContainer.SpriteSheet, new Vector2(rectangle.X, rectangle.Y), Game1.WHitePixelRect, color, 0f, Vector2.Zero, new Vector2(rectangle.Width, rectangle.Height), SpriteEffects.None, 0f);
		}
	}
}
