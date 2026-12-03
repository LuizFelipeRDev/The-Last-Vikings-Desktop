using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network.Leaderboard;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.LeaderboardView.LeaderBoardTableDisplay;

internal class EntryContent : GameObject
{
	private bool DrawImage;

	public string Text;

	private float TextScaleModifier;

	public EntryContent(bool IsHeading, EntryBoxType entryboxtype, LeaderBoardEntry leaderboardentry)
	{
		TextScaleModifier = 1f;
		scale = 4f;
		if (IsHeading)
		{
			SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
			switch (entryboxtype)
			{
			case EntryBoxType.Face:
				Text = Localization.GetText(1709);
				break;
			case EntryBoxType.Name:
				Text = Localization.GetText(1710);
				break;
			case EntryBoxType.Rank:
				Text = Localization.GetText(1711);
				break;
			case EntryBoxType.Score:
				Text = Localization.GetText(352);
				break;
			}
			Vector2 vector = SpringFontUtil.MeasureString(Text, AssetContainer.PixelFont);
			vLocation.X -= vector.X * scale * 0.5f;
		}
		else
		{
			switch (entryboxtype)
			{
			case EntryBoxType.Face:
				DrawRect = new Rectangle(377, 127, 17, 17);
				SetDrawOriginToCentre();
				DrawImage = true;
				scale = 2f;
				break;
			case EntryBoxType.Name:
				Text = leaderboardentry.PlayerDisplayName;
				if (Text != null && Text.Length > 0)
				{
					Vector2 vector2 = SpringFontUtil.MeasureString(Text, AssetContainer.PixelFont);
					float num = 120f;
					TextScaleModifier = Math.Min(1f, num / vector2.X);
				}
				break;
			case EntryBoxType.Rank:
				Text = leaderboardentry.GlobalPosition.ToString() ?? "";
				break;
			case EntryBoxType.Score:
				Text = leaderboardentry.Score.ToString() ?? "";
				break;
			}
			if (!DrawImage)
			{
				switch (entryboxtype)
				{
				case EntryBoxType.Face:
					vLocation.X -= EntryBox.FaceWidth * 0.5f;
					break;
				case EntryBoxType.Name:
					vLocation.X -= EntryBox.NameWidthWidth * 0.5f;
					break;
				case EntryBoxType.Rank:
					vLocation.X -= EntryBox.RankWidth * 0.5f;
					break;
				case EntryBoxType.Score:
					vLocation.X -= EntryBox.ScoreWidth * 0.5f;
					break;
				}
				vLocation.X += 10f;
			}
		}
		if (!DrawImage)
		{
			vLocation.Y -= 3.5f * scale;
		}
	}

	public void UpdateEntryContent()
	{
	}

	public void DrawwEntryContent(SpriteBatch pointspritebatch, Vector2 Position, bool IsPlayer)
	{
		if (DrawImage)
		{
			Draw(pointspritebatch, AssetContainer.UISheet, Position);
			return;
		}
		float num = 1f;
		if (IsPlayer)
		{
			num = 0.2f + FlashingAlpha.Medium.fAlpha * 0.8f;
		}
		TextFunctions.DrawTextWithDropShadow(Text, scale * TextScaleModifier, vLocation + Position, GetColour(), fAlpha * num, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
