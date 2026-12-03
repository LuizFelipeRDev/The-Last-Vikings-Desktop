using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LandBattles.LandBattleCombat;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;
using TinyNiceVikings.TownMenu.ShortCuts;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.BoatAssignmentDisplay;

internal class BoatAssignerPortraitFrame : GameObject
{
	private List<HeroIcon> heroicons;

	public float WidthOfIcons;

	private static GameObject SeatIsNotPurchased;

	private int SeatsBuilt;

	public BoatAssignerPortraitFrame(Player player, int _SeatsBuilt, int MaxSeats, bool IsForBoat)
	{
		SeatsBuilt = _SeatsBuilt;
		if (SeatIsNotPurchased == null)
		{
			SeatIsNotPurchased = new GameObject();
			SeatIsNotPurchased.DrawRect = ShortCutData.GetShortCutRect(SHORTCUT.BuySeat, out var _);
			SeatIsNotPurchased.SetDrawOriginToCentre();
			SeatIsNotPurchased.scale = 1f;
		}
		ResetIcons(player, MaxSeats, SeatsBuilt, IsForBoat);
	}

	public void ResetIcons(Player player, int MaxSeats, int SeatsBuilt, bool IsForBoat)
	{
		heroicons = new List<HeroIcon>();
		bool flag = false;
		List<int> list = player.herostatusinfo.HeroesForPVP;
		if (!IsForBoat)
		{
			list = player.herostatusinfo.HeroesForLandBattles;
			CombatManager.PurchasedAnUpgradeInTheSuegeTower_ResetArmy = true;
		}
		for (int i = 0; i < MaxSeats; i++)
		{
			if (i < list.Count)
			{
				EVOLUTIONTYPE evotype = EVOLUTIONTYPE.None;
				if (player.herostatusinfo.herostatuses[list[i]].GetEvolutionLevel() == 1)
				{
					evotype = EVOLUTIONTYPE.IsLevelOne;
				}
				HeroIcon heroIcon = new HeroIcon((HEROTYPE)list[i], player, _IsForBeachBattle: false, _IsRevealView: false, IsReadyToLevelUp: false, evotype, ScaleDownForUltraWide: true);
				if (!IsForBoat)
				{
					heroIcon.SetUpForSiegeTowerView();
				}
				heroicons.Add(heroIcon);
			}
			else
			{
				HeroIcon heroIcon2 = new HeroIcon(_IsForPVPArmy_andIsUnnasigned: true, ScaleDownForUltraWide: true);
				if (!flag)
				{
					flag = true;
					heroIcon2.Selected = true;
				}
				heroicons.Add(heroIcon2);
			}
		}
		if (!flag)
		{
			heroicons[heroicons.Count - 1].Selected = true;
		}
		for (int j = 0; j < heroicons.Count; j++)
		{
			heroicons[j].vLocation.X -= 50 + j * 110 + 7;
			heroicons[j].vLocation.X *= Sengine.UltraWideSreenDownardsMultiplier;
			heroicons[j].vLocation.X += 7f * Sengine.UltraWideSreenUpwardsMultiplier;
			heroicons[j].vLocation.X -= 7f;
			heroicons[j].vLocation.Y -= 50f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
			if (j >= SeatsBuilt)
			{
				heroicons[j].SetAboveMaxSeats();
			}
		}
		if (!IsForBoat)
		{
			for (int k = 0; k < heroicons.Count; k++)
			{
				if (k < 4)
				{
					heroicons[k].SetUpForSiegeTowerSkill(IsSkillSlot: true);
				}
				else
				{
					heroicons[k].SetUpForSiegeTowerSkill(IsSkillSlot: false);
				}
			}
		}
		WidthOfIcons = (float)(heroicons.Count * 110) * Sengine.UltraWideSreenDownardsMultiplier;
	}

	public int UpdateBoatAssignerPortraitFrame(Vector2 Offset, Player player, float DeltaTime)
	{
		int result = -1;
		SeatIsNotPurchased.fAlpha = 0.1f + FlashingAlpha.Medium.fAlpha * 0.4f;
		for (int i = 0; i < heroicons.Count; i++)
		{
			if (!heroicons[i].UpdateHeroIcon(Offset, player.player.touchinput, DeltaTime, TouchIsInFrame: true))
			{
				continue;
			}
			result = i;
			for (int j = 0; j < heroicons.Count; j++)
			{
				if (j != i)
				{
					heroicons[j].Deselect();
				}
			}
		}
		return result;
	}

	public void DrawBoatAssignerPortraitFrame(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < heroicons.Count; i++)
		{
			heroicons[i].DrawHeroIcon(pointspritebatch, Offset);
			if (i >= SeatsBuilt)
			{
				SeatIsNotPurchased.Draw(pointspritebatch, AssetContainer.UISheet, heroicons[i].vLocation + Offset);
			}
		}
	}
}
