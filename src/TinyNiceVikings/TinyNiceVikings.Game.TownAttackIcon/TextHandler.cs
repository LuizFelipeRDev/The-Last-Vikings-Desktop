using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class TextHandler
{
	private string NameOfTown;

	private string RechargeTime;

	private string Relic;

	private Color Brown;

	private Color Grey;

	private float falpha;

	private Vector2 HeadingPos;

	private Vector2 DifficultyPos;

	private Vector2 RelicPos;

	public TextHandler()
	{
		Brown = new Color(ColourData.BrownTextColour.X, ColourData.BrownTextColour.Y, ColourData.BrownTextColour.Z);
		Grey = new Color(ColourData.GreyTextColour.X, ColourData.GreyTextColour.Y, ColourData.GreyTextColour.Z);
		RechargeTime = "DIFFICULTY";
		Relic = Localization.GetText(1529);
		HeadingPos = new Vector2(0f, -130f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		DifficultyPos = new Vector2(0f, -70f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		if (FlagSettings.ShowCoinsOnRelicMap)
		{
			RelicPos = new Vector2(0f, -10f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
		else
		{
			RelicPos = new Vector2(0f, -70f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
	}

	public void SetUpNewTextHandler(TownName townname, int ActiveStars, bool IsBlockedForTutorial, bool IsHeld, bool Usingbarricadehint, bool ISCOlo)
	{
		falpha = 1f;
		if (IsBlockedForTutorial)
		{
			Relic = Localization.GetText(312);
		}
		else if (!IsHeld)
		{
			Relic = Localization.GetText(1529);
		}
		else if (ISCOlo)
		{
			Relic = Localization.GetText(313);
		}
		else if (Usingbarricadehint)
		{
			Relic = Localization.GetText(314);
		}
		else
		{
			Relic = Localization.GetText(315);
			falpha = 0.6f;
		}
		NameOfTown = WorldLayoutData.GetTownName((int)townname);
		if (ActiveStars == 5)
		{
			RechargeTime = Localization.GetText(316);
		}
		switch (ActiveStars)
		{
		case 5:
			RechargeTime = Localization.GetText(316);
			break;
		case 4:
			RechargeTime = Localization.GetText(317);
			break;
		case 3:
			RechargeTime = Localization.GetText(318);
			break;
		case 2:
			RechargeTime = Localization.GetText(319);
			break;
		case 1:
			RechargeTime = Localization.GetText(320);
			break;
		case 0:
			RechargeTime = Localization.GetText(321);
			break;
		}
	}

	public void DrawTextHandler(SpriteBatch pointspritebatch, Vector2 CenterOfBox)
	{
		TextFunctions.DrawJustifiedText(NameOfTown, 3f, HeadingPos + CenterOfBox, Brown, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		if (FlagSettings.ShowCoinsOnRelicMap)
		{
			TextFunctions.DrawJustifiedText(RechargeTime, 3f, DifficultyPos + CenterOfBox, Grey, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		}
		TextFunctions.DrawJustifiedText(Relic, 3f, RelicPos + CenterOfBox, Grey, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
	}
}
