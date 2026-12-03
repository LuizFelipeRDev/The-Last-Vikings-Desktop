using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.GameUI.Distance.HighscoreOverlay;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Game.GameUI.Distance;

internal class HighScoreNumberDisplay : GameObject
{
	private string Name;

	private int CurrentNextScoreTargetDistance;

	private GameObject NameObject;

	private GameObject Value;

	private FaceBookIcon facebookicon;

	private bool ShowingFB;

	private static Highscoreoverlaymanager highscoreoverlaymanager;

	private bool PlayerIsBest;

	private float SHowingBeatenTimer;

	private float ScaleMultiplier;

	private int CurrentIndex;

	private int StartingIndex;

	private int PlayerBextScore;

	private float ScaleModifierForLongNameString;

	private bool EntryIsPlayer;

	public HighScoreNumberDisplay(Player player, bool ShowFacebookLogIn)
	{
		CurrentIndex = -1;
		PlayerBextScore = player.stats.GetBestDistance_DisplayInt();
		ScaleMultiplier = 1f;
		highscoreoverlaymanager = new Highscoreoverlaymanager();
		highscoreoverlaymanager.Reset();
		player.livestats.getNextBestFriendForScoreDislay(player.stats.GetBestDistance_DisplayInt(), ref CurrentIndex, player.stats.GetBestDistance_DisplayInt());
		player.livestats.GetnextFriendForScoreDislay(ref Name, ref CurrentNextScoreTargetDistance, CurrentIndex, out PlayerIsBest, out EntryIsPlayer);
		StartingIndex = CurrentIndex;
		NameObject = new GameObject();
		NameObject.scale = 3f;
		NameObject.SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		NameObject.vLocation = new Vector2(20f, 3f);
		Value = new GameObject();
		Value.vLocation = new Vector2(NameObject.vLocation.X, NameObject.vLocation.Y + 25f);
		Value.scale = 3f;
		ScaleModifierForLongNameString = 1f;
		if (ShowFacebookLogIn)
		{
			facebookicon = new FaceBookIcon();
			facebookicon.scale = 2f;
			ShowingFB = true;
		}
		CheckNameSize();
	}

	private void CheckNameSize()
	{
		if (Name != null && Name.Length > 0)
		{
			Vector2 vector = SpringFontUtil.MeasureString(Name, AssetContainer.PixelFont);
			float num = 75f;
			ScaleModifierForLongNameString = Math.Min(1f, num / vector.X);
		}
	}

	public void UpdateHighScoreNumberDisplay(Player player, float DeltaTime)
	{
		int currentDistainceForRun = player.livestats.CurrentDistainceForRun;
		if (currentDistainceForRun > CurrentNextScoreTargetDistance && !PlayerIsBest)
		{
			highscoreoverlaymanager.ActivateNewBest(Name, EntryIsPlayer);
			if (player.stats.GetBestDistance_DisplayInt() < CurrentNextScoreTargetDistance)
			{
				player.livestats.JustBeatenThisriend_AddToLeaderboardLoasersList(CurrentIndex);
			}
			CurrentIndex++;
			player.livestats.GetnextFriendForScoreDislay(ref Name, ref CurrentNextScoreTargetDistance, CurrentIndex, out PlayerIsBest, out EntryIsPlayer);
			CheckNameSize();
			ScaleMultiplier = 0f;
			NameObject.fTargetGreen = 1f;
			NameObject.fTargetRed = 1f;
			NameObject.fTargetBlue = 1f;
			NameObject.fColourTransitionTime = 2f;
		}
		if (ScaleMultiplier != 1f)
		{
			ScaleMultiplier += DeltaTime * 2f;
			if (ScaleMultiplier > 1f)
			{
				ScaleMultiplier = 1f;
			}
		}
		highscoreoverlaymanager.UpdateHighscoreoverlaymanager(DeltaTime);
	}

	public void DrawHighScoreNumberDisplay(SpriteBatch pointspritebatch, Vector2 Offset, bool ShowFacebookLogIn, int PlayersCurrentScore)
	{
		if (ShowFacebookLogIn)
		{
			Offset.Y += 25f;
			Offset.X += 10f;
			facebookicon.scale = 2f;
			facebookicon.DrawFacebookIcon(pointspritebatch, NameObject.vLocation + Offset);
			Offset.X += 30f;
			Offset.Y -= 11f;
			TextFunctions.DrawTextWithDropShadow("USE FACEBOOK", NameObject.scale, NameObject.vLocation + Offset, NameObject.GetColour(), NameObject.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
		else
		{
			TextFunctions.DrawTextWithDropShadow(Name, NameObject.scale * ScaleMultiplier * ScaleModifierForLongNameString, NameObject.vLocation + Offset, NameObject.GetColour(), NameObject.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
			if (PlayerIsBest)
			{
				if (PlayersCurrentScore > PlayerBextScore)
				{
					TextFunctions.DrawTextWithDropShadow("NEW BEST! " + PlayersCurrentScore, Value.scale * ScaleMultiplier, Value.vLocation + Offset, Color.YellowGreen, NameObject.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
				}
				else
				{
					TextFunctions.DrawTextWithDropShadow(PlayerBextScore.ToString() ?? "", Value.scale * ScaleMultiplier, Value.vLocation + Offset, NameObject.GetColour(), NameObject.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
				}
			}
			else
			{
				TextFunctions.DrawTextWithDropShadow(CurrentNextScoreTargetDistance.ToString() ?? "", Value.scale * ScaleMultiplier, Value.vLocation + Offset, NameObject.GetColour(), NameObject.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
			}
		}
		highscoreoverlaymanager.DrawHighscoreoverlaymanager(pointspritebatch);
	}
}
