using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network.Leaderboard;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.LeaderboardView.LeaderBoardTableDisplay;

internal class EntryBox : GameObject
{
	internal static float FaceWidth = 150f;

	internal static float RankWidth = 200f;

	internal static float NameWidthWidth = 500f;

	internal static float ScoreWidth = 150f;

	internal static float HeightOfEntry = 60f;

	private EntryBoxType entryboxtype;

	private Vector2 vScale;

	public EntryContent entrycontent;

	private bool IsPlayer;

	public EntryBox(int HorizontalIndex, int LateralIndex, LeaderBoardEntry leaderboardentry, bool IsHeading = false)
	{
		entryboxtype = (EntryBoxType)HorizontalIndex;
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		float num = 1024f - (RankWidth + FaceWidth + NameWidthWidth + ScoreWidth);
		num /= 2f;
		vLocation = new Vector2(num + RankWidth * 0.5f, 0f);
		if (HorizontalIndex > 0)
		{
			vLocation.X += RankWidth * 0.5f;
			vLocation.X += FaceWidth * 0.5f;
		}
		if (HorizontalIndex > 1)
		{
			vLocation.X += FaceWidth * 0.5f;
			vLocation.X += NameWidthWidth * 0.5f;
		}
		if (HorizontalIndex > 2)
		{
			vLocation.X += NameWidthWidth * 0.5f;
			vLocation.X += ScoreWidth * 0.5f;
		}
		float num2 = 2f;
		switch (entryboxtype)
		{
		case EntryBoxType.Rank:
			vScale = new Vector2(RankWidth - num2, HeightOfEntry - num2);
			break;
		case EntryBoxType.Face:
			vScale = new Vector2(FaceWidth - num2, HeightOfEntry - num2);
			break;
		case EntryBoxType.Name:
			vScale = new Vector2(NameWidthWidth - num2, HeightOfEntry - num2);
			break;
		case EntryBoxType.Score:
			vScale = new Vector2(ScoreWidth - num2, HeightOfEntry - num2);
			break;
		}
		SetAllColours(ColourData.BrownTextColour.X, ColourData.BrownTextColour.Y, ColourData.BrownTextColour.Z);
		if (HorizontalIndex % 2 == 0)
		{
			SetAlpha(0.6f);
			if (LateralIndex % 2 == 0)
			{
				SetAlpha(0.3f);
			}
		}
		else
		{
			SetAlpha(0.5f);
			if (LateralIndex % 2 == 0)
			{
				SetAlpha(0.2f);
			}
		}
		if (IsHeading)
		{
			SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		}
		entrycontent = new EntryContent(IsHeading, entryboxtype, leaderboardentry);
	}

	public void SetToPlayer()
	{
		IsPlayer = true;
		fRed *= 0.2f;
		fBlue *= 0.2f;
		fTargetRed = fRed;
		fTargetBlue = fBlue;
		fGreen += 0.4f;
		if (fGreen > 0.8f)
		{
			fGreen = 0.8f;
		}
		fTargetGreen = fGreen;
	}

	public void UpdateEntryBox()
	{
	}

	public void DrawEntryBox(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vScale);
		entrycontent.DrawwEntryContent(pointspritebatch, Offset + vLocation, IsPlayer);
	}
}
