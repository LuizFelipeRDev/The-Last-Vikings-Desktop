using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LandBattles.LandBattleCombat;
using TinyNiceVikings.Network.Social;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.PlayerNameDisplay;

internal class PlayerNameDisplayManager : GameObject
{
	private string Name;

	private bool IsForLandBattle;

	public PlayerNameDisplayManager(bool _IsForLandBattle)
	{
		IsForLandBattle = _IsForLandBattle;
		SetAllColours(ColourData.BrightGoldTextColour.X, ColourData.BrightGoldTextColour.Y, ColourData.BrightGoldTextColour.Z);
		scale = 4f;
		vLocation = new Vector2(0f, 0f - (80f + 15f * Sengine.ScreenRatioUpwardsMultiplier.Y));
		vLocation.Y = (float)Math.Round(vLocation.Y);
	}

	public void SetUpForPlayer(Player player)
	{
		if (player.socialData.DisplayNameHasBeenSet)
		{
			Name = player.socialData.GetMainDisplayName();
		}
		else
		{
			if (player.herostatusinfo.HeroesForLandBattles.Count > 0)
			{
				Name = HeroNames.GetHeroTypeToString((HEROTYPE)player.herostatusinfo.HeroesForLandBattles[0]);
			}
			else
			{
				Name = "VIKINGS!";
			}
			if (IsForLandBattle)
			{
			}
		}
		Social_ID_Pair bestSocialID = player.socialData.GetBestSocialID();
		bool WasTrimmed = false;
		Name = TextFunctions.TrimString(100f, Name, AssetContainer.PixelFont, IfTrimRemoveOneExtraCharacterSoYouCanAddADashOrSomethingOutsideOfThisFunction: true, out WasTrimmed);
		if (WasTrimmed)
		{
			Name += "...";
		}
	}

	public void SetForOpponent()
	{
		if (!IsForLandBattle)
		{
			Name = OponentManager.currentoponent.DisplayName;
		}
		else
		{
			Name = EnemyArmyManager.CurrentEnemyDisplayName;
		}
	}

	public void UpdatePlayerNameDisplayManager(float DeltaTime)
	{
	}

	public void DrawPlayerNameDisplayManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Name != null)
		{
			TextFunctions.DrawJustifiedText(Name, AssetContainer.TextScaleFour, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		}
	}
}
