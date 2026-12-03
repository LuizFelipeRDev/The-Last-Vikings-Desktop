using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer;

internal class TreasureTrackerCountdownWidget
{
	internal static Rectangle countdownFrameDrawRect = new Rectangle(195, 148, 64, 23);

	internal static Rectangle mariaIconDrawRect = new Rectangle(759, 150, 34, 34);

	private GameObject countdownFrame;

	private TextObject countdownTextObject;

	private GameObject mariaIcon;

	private string trackerIsAvailableDisplayString = "READY ";

	private float measuredStringSizeForTimer;

	private float measuredStringSizeForAvailableText;

	private bool hadInternetTimeOnConstruct = false;

	private bool isDrawing = false;

	public TreasureTrackerCountdownWidget(CheckInSystem _checkInSystem)
	{
		trackerIsAvailableDisplayString = Localization.GetText(963);
		mariaIcon = new GameObject();
		mariaIcon.DrawRect = mariaIconDrawRect;
		mariaIcon.DrawOrigin.X = mariaIcon.DrawRect.Width;
		mariaIcon.DrawOrigin.Y = 4f;
		mariaIcon.scale = 0.8f;
		mariaIcon.vLocation.X = -6f;
		mariaIcon.vLocation.Y = 0f;
		countdownFrame = new GameObject();
		countdownFrame.DrawRect = countdownFrameDrawRect;
		countdownFrame.scale = 1f;
		countdownFrame.DrawOrigin = new Vector2(countdownFrame.DrawRect.Width, 0f);
		countdownFrame.vLocation.X = -6f;
		countdownFrame.vLocation.Y = 0f;
		countdownFrame.SetAllColours(1f, 1f, 1f);
		countdownFrame.fTargetAlpha = (countdownFrame.fAlpha = 1f);
		countdownTextObject = new TextObject();
		countdownTextObject.scale = 3f;
		countdownTextObject.DrawOrigin = Vector2.Zero;
		countdownTextObject.SetAllColours((float)(int)Color.PeachPuff.R / 255f, (float)(int)Color.PeachPuff.G / 255f, (float)(int)Color.PeachPuff.B / 255f);
		countdownTextObject.fTargetAlpha = (countdownTextObject.fAlpha = 1f);
		countdownTextObject.vLocation.X = (0f - mariaIcon.scale) * (float)mariaIcon.DrawRect.Width;
		countdownTextObject.vLocation.Y = 0f;
		countdownTextObject.stringToDraw = "55:55:55 ";
		countdownTextObject.SetText(countdownTextObject.stringToDraw, AssetContainer.RevisedPixelFont, CenterJustify: false, RightJustify: true, ForceUpperCase: false, countdownTextObject.stringToDraw);
		measuredStringSizeForTimer = countdownTextObject.MeasuredStringSize.X;
		countdownTextObject.stringToDraw = trackerIsAvailableDisplayString;
		countdownTextObject.SetText(countdownTextObject.stringToDraw, AssetContainer.RevisedPixelFont, CenterJustify: false, RightJustify: true, ForceUpperCase: false, countdownTextObject.stringToDraw);
		measuredStringSizeForAvailableText = countdownTextObject.MeasuredStringSize.X;
		if (_checkInSystem.TreasureTrackerHasBeenClaimedToday)
		{
			mariaIcon.fAlpha = (mariaIcon.fTargetAlpha = 0.3f);
			countdownTextObject.fAlpha = (countdownTextObject.fTargetAlpha = 0.3f);
		}
		else
		{
			mariaIcon.fAlpha = (mariaIcon.fTargetAlpha = 1f);
			countdownTextObject.fAlpha = (countdownTextObject.fTargetAlpha = 1f);
		}
		hadInternetTimeOnConstruct = Game1.timemanager.IsCurrentlyUsingServerTime;
	}

	public void UpdateTreasureTrackerFrame(float _deltaTime, CheckInSystem _checkInSystem)
	{
		string text = "MARIA IS MISSING!";
		isDrawing = false;
		if (_checkInSystem.TreasureTrackerHasBeenClaimedToday)
		{
			isDrawing = true;
			try
			{
				bool WasServerTime;
				DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
				DateTime end_Time = new DateTime(dateTimeNow.Year, dateTimeNow.Month, dateTimeNow.Day).AddDays(1.0);
				text = TimeUtils.GetDifferenceInTimeAsString(end_Time, dateTimeNow) + " ";
			}
			catch (Exception)
			{
				text = "24:59:59";
			}
			countdownTextObject.fTargetRed = ColourData.GreyBrownTextColour.X;
			countdownTextObject.fTargetGreen = ColourData.GreyBrownTextColour.Y;
			countdownTextObject.fTargetBlue = ColourData.GreyBrownTextColour.Z;
			if (mariaIcon.fTargetAlpha != 0.3f)
			{
				mariaIcon.fTargetAlpha = 0.3f;
				mariaIcon.fAlphaTransitionTime = 0.3f;
				countdownTextObject.fTargetAlpha = 0.3f;
				countdownTextObject.fAlphaTransitionTime = 0.3f;
			}
		}
		else
		{
			isDrawing = _checkInSystem.LocationOfTreasureTracker >= 0 && menuStateManager.menustate != MenuState.ReturnFromRaid;
			if (isDrawing)
			{
				text = trackerIsAvailableDisplayString;
				countdownTextObject.fTargetRed = (float)(int)Color.PeachPuff.R / 255f;
				countdownTextObject.fTargetGreen = (float)(int)Color.PeachPuff.G / 255f;
				countdownTextObject.fTargetBlue = (float)(int)Color.PeachPuff.B / 255f;
				if (mariaIcon.fTargetAlpha != 1f)
				{
					mariaIcon.fTargetAlpha = 1f;
					mariaIcon.fAlphaTransitionTime = 0.3f;
					countdownTextObject.fTargetAlpha = 1f;
					countdownTextObject.fAlphaTransitionTime = 0.3f;
				}
			}
		}
		if (!hadInternetTimeOnConstruct && _checkInSystem.TreasureTrackerHasBeenClaimedToday)
		{
			text = "DISCONNECTED ";
		}
		if (!string.IsNullOrEmpty(text))
		{
			countdownTextObject.SetText(text, AssetContainer.RevisedPixelFont, CenterJustify: false, RightJustify: true, ForceUpperCase: false, text);
		}
		countdownFrame.UpdateColours(_deltaTime);
		countdownTextObject.UpdateColours(_deltaTime);
		mariaIcon.UpdateColours(_deltaTime);
	}

	public void DrawTreasureTrackerFrame(SpriteBatch _pointSpriteBatch, Vector2 _offset, Player player)
	{
		if (isDrawing)
		{
			float num = (player.checkInSystem.TreasureTrackerHasBeenClaimedToday ? measuredStringSizeForTimer : measuredStringSizeForAvailableText);
			if (!hadInternetTimeOnConstruct && player.checkInSystem.TreasureTrackerHasBeenClaimedToday)
			{
				num = 1.6f * measuredStringSizeForTimer;
			}
			float x = (num * countdownTextObject.scale + (float)mariaIcon.DrawRect.Width * mariaIcon.scale) / (float)countdownFrame.DrawRect.Width;
			countdownFrame.Draw(_pointSpriteBatch, AssetContainer.UISheet, _offset, new Vector2(x, 1.1f * Sengine.ScreenRatioUpwardsMultiplier.Y));
			mariaIcon.Draw(_pointSpriteBatch, AssetContainer.SpriteSheet2, _offset);
			countdownTextObject.DrawText(AssetContainer.RevisedPixelFont, _pointSpriteBatch, _offset, DrawWithDropShadow: false);
		}
	}
}
