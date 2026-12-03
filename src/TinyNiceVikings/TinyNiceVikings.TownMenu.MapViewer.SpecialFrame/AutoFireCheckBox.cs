using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network.Social.GameFriendViewer;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.TownMenu.MapViewer.SpecialFrame;

internal class AutoFireCheckBox
{
	private CheckBox checkbox;

	private GameObject BGFrame;

	private string Text;

	private GameObject TextObj;

	private Vector2 BGFrameSCale;

	private Vector2 Pos;

	private Vector2 OffsetForTickBox;

	private bool Active;

	private bool IsTutorial;

	public bool IsShowingHint;

	private TapReminder tapreminder;

	private bool IsOn;

	public AutoFireCheckBox(Player player, Vector2 BBPosition)
	{
		IsShowingHint = player.livestats.ShowAutoFireHint;
		if (IsShowingHint)
		{
			tapreminder = new TapReminder();
		}
		Active = player.stats.TotalRaidsAttempted > 1;
		checkbox = new CheckBox();
		TextObj = new GameObject();
		TextObj.SetAllColours(ColourData.GoldTextColour);
		TextObj.scale = AssetContainer.TextBoxTextSize;
		BGFrame = new GameObject();
		BGFrame.SetAllColours(ColourData.StandardDarkBGCenter);
		BGFrame.DrawRect = Game1.WHitePixelRect;
		BGFrame.SetDrawOriginToCentre();
		BGFrameSCale = new Vector2(300f, 50f);
		SetText(player);
		Pos = new Vector2(940f - BGFrameSCale.X * 0.5f, BBPosition.Y);
		OffsetForTickBox.X = 0f - BGFrameSCale.X * 0.5f;
		OffsetForTickBox.X += 30f;
		TextObj.vLocation.X = OffsetForTickBox.X + 30f;
		TextObj.vLocation.Y = -12f;
	}

	private void SetText(Player player)
	{
		checkbox.SetTicked(player.stats.IsUsingAutoFire);
		if (player.stats.IsUsingAutoFire)
		{
			Text = Localization.GetText(2119);
			TextObj.SetAllColours(ColourData.GoldTextColour);
		}
		else
		{
			Text = Localization.GetText(2120);
			TextObj.SetAllColours(ColourData.PaleGreyTextColourForRouteIcons);
		}
	}

	public void UpdateAutoFireCheckBox(float DeltaTime, Player player, Vector2 Offset)
	{
		if (!Active)
		{
			return;
		}
		if (IsShowingHint)
		{
			if (!player.stats.IsUsingAutoFire)
			{
				IsOn = true;
				BGFrame.SetAllColours(ColourData.MainGreen);
				BGFrame.AlphaCycle(0.5f, 1f, 0.6f);
				BGFrame.UpdateColours(DeltaTime);
			}
			else
			{
				IsOn = false;
				BGFrame.SetAllColours(ColourData.StandardDarkBGCenter);
				BGFrame.SetAlpha(1f);
			}
			tapreminder.UpdateSCreenSpaceTapReminder(DeltaTime, Vector2.Zero);
		}
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, Pos + Offset + OffsetForTickBox, 1f, 100f, FriendDisplayEntryBox.HeightOfEntry, player.player.touchinput.MultiTouchTapArray[0]))
		{
			player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-1000f, -10000f);
			player.stats.IsUsingAutoFire = !player.stats.IsUsingAutoFire;
			SetText(player);
		}
	}

	public void DrawAutoFireCheckBox(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Active)
		{
			BGFrame.Draw(pointspritebatch, AssetContainer.SpriteSheet, Pos + Offset, BGFrameSCale);
			checkbox.DrawCheckBox(pointspritebatch, Offset + Pos + OffsetForTickBox);
			TextFunctions.DrawTextWithDropShadow(Text, TextObj.scale, TextObj.vLocation + Offset + Pos, TextObj.GetColour(), TextObj.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
			if (IsShowingHint && IsOn)
			{
				tapreminder.SetPosition(Offset + Pos + OffsetForTickBox + new Vector2(0f, -30f * Sengine.ScreenRatioUpwardsMultiplier.Y));
				tapreminder.DrawTapReminder(pointspritebatch);
				TextFunctions.DrawTextWithDropShadow(Localization.GetText(2121), AssetContainer.TextBoxTextSize, TextObj.vLocation + Offset + Pos + new Vector2(-80f, 0f), Color.White, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: true);
			}
		}
	}
}
