using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.NotFoundS;

internal class NotFoundManager
{
	private DescriptionLB description;

	private GameObject boatsprite;

	private StaminaBar staminabar;

	private DescriptionLB Staminadescription;

	private S_Heading heading;

	private Texture2D texture;

	public NotFoundManager(int RewardIndex, TownName town, Player player, int Wave)
	{
		BoatType boattypeforseabattle = BoatType.None;
		Weapon weaponforlandbattle = Weapon.None;
		HEROTYPE Heroforlandbattle = HEROTYPE.None;
		int HeroStones = 0;
		int PetTokens = 0;
		PETTYPE pettype = PETTYPE.None;
		int AdditionalStminaNibblets = 0;
		TargetRewards.GetRewardIndexToReward(RewardIndex, ref boattypeforseabattle, ref weaponforlandbattle, ref Heroforlandbattle, ref HeroStones, ref PetTokens, ref pettype, ref AdditionalStminaNibblets);
		if (boattypeforseabattle != BoatType.None)
		{
			string boatName = BoatData.GetBoatName(boattypeforseabattle);
			description = new DescriptionLB(Localization.GetText(2081) + boatName);
		}
		else
		{
			description = new DescriptionLB(Localization.GetText(2082));
		}
		heading = new S_Heading(LandBattle: false, 500f, ForceCentreJustify: true);
		heading.SetText(Localization.GetText(2083));
		boatsprite = new GameObject();
		boatsprite.DrawRect = TargetRewards.GetRewardIconRect(RewardIndex, ref texture);
		boatsprite.vLocation = new Vector2(0f, 360f);
		boatsprite.scale = 3f;
		boatsprite.SetDrawOriginToCentre();
		if (AdditionalStminaNibblets > 0)
		{
			staminabar = new StaminaBar(player, AdditionalStminaNibblets);
			Staminadescription = new DescriptionLB(Localization.GetText(2084) + AdditionalStminaNibblets);
			Staminadescription.Pos.Y += 280f;
			staminabar.Location.Y = Staminadescription.Pos.Y + 90f;
		}
	}

	public void UpdateNotFoundManager(float DeltaTime, Player player)
	{
		description.UpdateDescription(DeltaTime);
		if (staminabar != null)
		{
			staminabar.UpdateStaminaBar(DeltaTime, player);
		}
	}

	public void DrawNotFoundManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		heading.DrawS_Heading(pointspritebatch, Offset);
		description.DrawDescription(pointspritebatch, Offset);
		boatsprite.Draw(pointspritebatch, texture, Offset);
		if (staminabar != null)
		{
			staminabar.DrawStaminaBar(pointspritebatch, Offset, IsOnNewBoatSummary: true);
			Staminadescription.DrawDescription(pointspritebatch, Offset);
		}
	}
}
