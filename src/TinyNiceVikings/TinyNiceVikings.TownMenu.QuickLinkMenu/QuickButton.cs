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

	private static GameObject FocusPlate;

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
			FocusPlate = new GameObject();
			FocusPlate.DrawRect = StretchyBit.DrawRect;
			FocusPlate.SetDrawOriginToCentre();
			FocusPlate.SetAllColours(ColourData.BrightGoldTextColour);
			FocusPlate.fAlpha = 0.75f;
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
		if (Focused)
		{
			FocusPlate.Draw(pointspritebatch, AssetContainer.UISheet, Position + vLocation, new Vector2(StretchyBitScale.X + 24f, StretchyBitScale.Y + 4f));
		}
		StretchyBit.Draw(pointspritebatch, AssetContainer.UISheet, Position + vLocation, StretchyBitScale);
		LeftEnd.Draw(pointspritebatch, AssetContainer.UISheet, Position + EndLocation + vLocation);
		RightEnd.Draw(pointspritebatch, AssetContainer.UISheet, Position + vLocation - EndLocation);
		Color textColour = (Focused ? new Color(ColourData.BrightGoldTextColour.X, ColourData.BrightGoldTextColour.Y, ColourData.BrightGoldTextColour.Z) : TextObject.GetColour());
		TextFunctions.DrawJustifiedText(TextName, TextObject.scale, Position + vLocation, textColour, TextObject.fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
