using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.AttackButton;
using TinyNiceVikings.Game.Events.HUD.LevelTarget;
using TinyNiceVikings.Game.RowBar;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Game.Events.HUD;

internal class CountdownManager : GameObject
{
	public float TimeRemianing;

	private int LastSecondTime;

	private GameObject heading;

	public bool TimeIsUp;

	private string TRemain;

	private GameObject BoxAtTop;

	private Vector2 vSCaleForTimeRemaining;

	private Vector2 vSCaleForTime;

	public CountdownManager(EventHolder eventholder)
	{
		TimeRemianing = eventholder.EventTimer;
		LastSecondTime = 60;
		SetAllColours(ColourData.MainGreen);
		vLocation = new Vector2(512f, 92f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		scale = AssetContainer.TextScaleSix;
		heading = new GameObject();
		heading.vLocation = new Vector2(512f, 40f * Sengine.ScreenRationReductionMultiplier.Y);
		heading.scale = AssetContainer.TextBoxTextSize;
		heading.SetAllColours(ColourData.GoldTextColour);
		TimeIsUp = false;
		TRemain = Localization.GetText(257);
		BoxAtTop = new GameObject();
		BoxAtTop.DrawRect = Game1.WHitePixelRect;
		BoxAtTop.SetDrawOriginToCentre();
		BoxAtTop.SetAllColours(0f, 0f, 0f);
		BoxAtTop.SetAlpha(leveltargetManager.BGAlphs);
		vSCaleForTimeRemaining = SpringFontUtil.MeasureString(TRemain, AssetContainer.RevisedPixelFont);
		vSCaleForTimeRemaining *= heading.scale;
		vSCaleForTimeRemaining.X += 10f;
		vSCaleForTimeRemaining.Y += 10f;
		vSCaleForTime = SpringFontUtil.MeasureString("99", AssetContainer.RevisedPixelFont);
		vSCaleForTime *= scale;
		vSCaleForTime.X += 10f;
		vSCaleForTime.Y += 10f;
	}

	public void UpdateCountdownManager(float DeltaTime, bool UpdateActive, GaneOverHandler gameovermanager, RowBarManager rowbarmanager, AttackButtonManager attackbuttonmanager, Player player)
	{
		if (!player.livestats.IsOnHold)
		{
			TimeRemianing -= DeltaTime;
			if (TimeRemianing < (float)LastSecondTime)
			{
				LastSecondTime = (int)Math.Floor(TimeRemianing);
				if (LastSecondTime < 11)
				{
					SetColours(TargetColoursOnly: false, 0.4f, 1f, 0f, 0f, ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
				}
				if (LastSecondTime < 1)
				{
					SetAllColours(1f, 0f, 0f);
					TRemain = Localization.GetText(302);
					heading.SetAllColours(1f, 0f, 0f);
				}
			}
			if (TimeRemianing < 0f)
			{
				TimeRemianing = 0f;
				if (!TimeIsUp)
				{
					TimeIsUp = true;
					gameovermanager.SetGameOver(rowbarmanager, attackbuttonmanager, player, TimeUpForEvent: true);
				}
			}
		}
		UpdateColours(DeltaTime);
		UpdateColours(DeltaTime);
	}

	public void DrawCountdownManager(SpriteBatch pointspritebatch)
	{
		BoxAtTop.Draw(pointspritebatch, AssetContainer.SpriteSheet, heading.vLocation + new Vector2(0f, -3f * Sengine.ScreenRatioUpwardsMultiplier.Y), vSCaleForTimeRemaining);
		TextFunctions.DrawJustifiedText(TRemain, heading.scale, heading.vLocation, heading.GetColour(), heading.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		BoxAtTop.Draw(pointspritebatch, AssetContainer.SpriteSheet, vLocation + new Vector2(0f, -5f * Sengine.ScreenRatioUpwardsMultiplier.Y), vSCaleForTime);
		TextFunctions.DrawJustifiedText(((int)TimeRemianing).ToString() ?? "", scale, vLocation, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}
