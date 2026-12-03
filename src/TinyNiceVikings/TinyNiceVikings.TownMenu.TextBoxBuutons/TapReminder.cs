using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.TownAttackIcon;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.TextBoxBuutons;

internal class TapReminder : GameObject
{
	public Vector2 Position;

	public BouncingArrow bouncingarrow;

	private bool IsHold;

	private string TextToDraw;

	private bool IsSideWays;

	private bool SkipDrawText;

	public TapReminder(bool _IsHold = false, bool _IsSideWays = false, bool DrawNoText = false)
	{
		SkipDrawText = DrawNoText;
		scale = AssetContainer.TextScaleFour;
		IsSideWays = _IsSideWays;
		IsHold = _IsHold;
		if (IsHold)
		{
			TextToDraw = Localization.GetText(1490);
		}
		else
		{
			TextToDraw = Localization.GetText(1491);
		}
		bActive = true;
		bouncingarrow = new BouncingArrow();
		bouncingarrow.vLocation = new Vector2(0f, -20f);
		SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		if (IsSideWays)
		{
			bouncingarrow.Rotation = (float)Math.PI / 2f;
		}
	}

	public void UpdateSCreenSpaceTapReminder(float DeltaTime, Vector2 ScreenPosition)
	{
		bouncingarrow.UpdateBouncingArrow(DeltaTime);
		Position = ScreenPosition;
		GenericUpdate(DeltaTime);
	}

	public void SetPosition(Vector2 ScreenPosition)
	{
		Position = ScreenPosition;
	}

	public void UpdateTapReminder(float DeltaTime, Character hero)
	{
		bouncingarrow.UpdateBouncingArrow(DeltaTime);
		if (hero.personalTextBox != null)
		{
			Position = hero.personalTextBox.GetTopLeftLocationOfSpeechBubble();
			Vector2 topRightLocationOfSpeechBubble = hero.personalTextBox.GetTopRightLocationOfSpeechBubble();
			Position.X += (topRightLocationOfSpeechBubble.X - Position.X) * 0.5f;
			Position.X -= 10f;
			Position.Y -= 100f;
		}
		GenericUpdate(DeltaTime);
	}

	private void GenericUpdate(float DeltaTime)
	{
		ColourCycle(0.2f, ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z, 1f, 1f, 1f);
		UpdateColours(DeltaTime);
	}

	public void DrawTapReminder(SpriteBatch pointspritebatch)
	{
		if (!bActive)
		{
			return;
		}
		if (!IsSideWays)
		{
			if (!SkipDrawText)
			{
				TextFunctions.DrawJustifiedText(TextToDraw, scale, Position - new Vector2(0f, 60f), GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
			}
			bouncingarrow.DrawBouncingArrow(pointspritebatch, Position, 1f, IsSideWays);
		}
		else
		{
			if (!SkipDrawText)
			{
				TextFunctions.DrawJustifiedText(TextToDraw, scale, Position - new Vector2(-55f, 17f), GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
			}
			bouncingarrow.DrawBouncingArrow(pointspritebatch, Position, 1f, IsSideWays);
		}
	}
}
