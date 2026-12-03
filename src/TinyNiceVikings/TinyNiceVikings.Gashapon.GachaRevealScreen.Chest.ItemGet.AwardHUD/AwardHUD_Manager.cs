using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen.AwardHUD;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet.AwardHUD;

internal class AwardHUD_Manager
{
	private List<HUD_Piece> hudpieces;

	public Vector2 SlideOffset;

	private bool Active;

	private Vector2 VerticalStartPoint;

	private Award_OKButton awardOKButton;

	private bool HasUpdated;

	public AwardHUD_Manager(GachaPair gachapair)
	{
		HasUpdated = false;
		awardOKButton = new Award_OKButton();
		Active = false;
		SlideOffset = Vector2.Zero;
		List<HUDPieceDataPair> stringsForHUDPieces = GetStringsForHUDPieces(gachapair);
		hudpieces = new List<HUD_Piece>();
		for (int i = 0; i < stringsForHUDPieces.Count; i++)
		{
			HUD_Piece item = new HUD_Piece(stringsForHUDPieces[i], i);
			hudpieces.Add(item);
		}
		VerticalStartPoint = new Vector2(0f, 200f);
	}

	public void StartLerpyExit()
	{
		for (int i = 0; i < hudpieces.Count; i++)
		{
			hudpieces[i].StartLerpyExit(i);
		}
	}

	public bool UpdateAwardHUD_Manager(float DeltaTime, Player player)
	{
		Active = true;
		for (int i = 0; i < hudpieces.Count; i++)
		{
			hudpieces[i].UpdateHUD_Piece(DeltaTime);
		}
		if (hudpieces[hudpieces.Count - 1].LerpIsDone)
		{
			awardOKButton.Active = true;
		}
		bool result = false;
		if (HasUpdated)
		{
			result = awardOKButton.UpdateAward_OKButton(DeltaTime, player, UseReleaseTap: true);
		}
		HasUpdated = true;
		SlideOffset.X = hudpieces[0].Offset.X * 0.5f;
		return result;
	}

	public void DRawAwardHUD_Manager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Active)
		{
			for (int i = 0; i < hudpieces.Count; i++)
			{
				hudpieces[i].DrawHUD_Piece(pointspritebatch, VerticalStartPoint + Offset);
			}
			awardOKButton.DrawAward_OKButton(pointspritebatch, Offset);
		}
	}

	private List<HUDPieceDataPair> GetStringsForHUDPieces(GachaPair gachapair)
	{
		List<HUDPieceDataPair> list = new List<HUDPieceDataPair>();
		GACHATYPE gachaType = gachapair.GetGachaType();
		if (gachaType == GACHATYPE.Gold || gachapair.loottype == LootType.Gold)
		{
			HUDPieceDataPair item = new HUDPieceDataPair(Localization.GetText(411), HUDPIECTYPE.GoldHeading);
			list.Add(item);
			item = new HUDPieceDataPair("x " + gachapair.CountOrIndex, HUDPIECTYPE.GoldCount);
			list.Add(item);
		}
		else if (gachaType == GACHATYPE.Hero)
		{
			if (gachapair.HSo >= 0)
			{
				HUDPieceDataPair item = new HUDPieceDataPair(Localization.GetText(420), HUDPIECTYPE.HeroSoulsHeading);
				list.Add(item);
				item = new HUDPieceDataPair(Localization.GetText(427), HUDPIECTYPE.HeroDuplicate);
				list.Add(item);
				item = new HUDPieceDataPair(HeroNames.GetHeroTypeToString((HEROTYPE)gachapair.CountOrIndex), HUDPIECTYPE.HeroName);
				list.Add(item);
				item = new HUDPieceDataPair(Localization.GetText(420) + " " + gachapair.HSo, HUDPIECTYPE.HeroSouls);
				list.Add(item);
			}
			else
			{
				HUDPieceDataPair item = new HUDPieceDataPair(Localization.GetText(410), HUDPIECTYPE.HeroHeading);
				list.Add(item);
				item = new HUDPieceDataPair(HeroNames.GetHeroTypeToString((HEROTYPE)gachapair.CountOrIndex), HUDPIECTYPE.HeroName);
				list.Add(item);
				HeroInfoPack heroInfo = HeroData.GetHeroInfo((HEROTYPE)gachapair.CountOrIndex);
				GenericAttackUnit thisHero = HeroData.GetThisHero((HEROTYPE)gachapair.CountOrIndex, gachapair.Weapon_Or_Hero_Or_Pet_Level, gachapair.Evolution_OrPetTokenCount);
				item = new HUDPieceDataPair(Localization.GetText(2620) + (int)thisHero.AttackDmg, HUDPIECTYPE.Stat_Damage);
				list.Add(item);
				item = new HUDPieceDataPair(Localization.GetText(2621) + (int)thisHero.Evade, HUDPIECTYPE.Stat_Eva);
				list.Add(item);
				item = new HUDPieceDataPair(Localization.GetText(2622) + (int)thisHero.Critical, HUDPIECTYPE.Stat_Crit);
				list.Add(item);
			}
		}
		else if (gachapair.GetGachaType() == GACHATYPE.Resource)
		{
			HUDPieceDataPair item = new HUDPieceDataPair(LootTypes.GetLootTypeToString(gachapair.loottype), HUDPIECTYPE.ResourceHeading);
			list.Add(item);
			switch (gachapair.loottype)
			{
			case LootType.Wood:
				item = new HUDPieceDataPair("x " + gachapair.CountOrIndex, HUDPIECTYPE.WoodCount);
				break;
			case LootType.Nails:
				item = new HUDPieceDataPair("x " + gachapair.CountOrIndex, HUDPIECTYPE.NailsCount);
				break;
			case LootType.Cloth:
				item = new HUDPieceDataPair("x " + gachapair.CountOrIndex, HUDPIECTYPE.ClothCount);
				break;
			case LootType.Rope:
				item = new HUDPieceDataPair("x " + gachapair.CountOrIndex, HUDPIECTYPE.RopeCount);
				break;
			}
			list.Add(item);
		}
		else if (gachapair.GetGachaType() == GACHATYPE.Weapon)
		{
			HUDPieceDataPair item = new HUDPieceDataPair(Localization.GetText(409), HUDPIECTYPE.WepoanHeading);
			list.Add(item);
			item = new HUDPieceDataPair(WeaponData.GetWeaponName((Weapon)gachapair.CountOrIndex), HUDPIECTYPE.WeaponName);
			list.Add(item);
			GenericAttackUnit weaponPower = WeaponData.getWeaponPower((Weapon)gachapair.CountOrIndex, gachapair.Weapon_Or_Hero_Or_Pet_Level);
			item = new HUDPieceDataPair(Localization.GetText(2620) + weaponPower.AttackDmg, HUDPIECTYPE.Stat_Damage);
			list.Add(item);
			item = new HUDPieceDataPair(Localization.GetText(2621) + weaponPower.Evade, HUDPIECTYPE.Stat_Eva);
			list.Add(item);
			item = new HUDPieceDataPair(Localization.GetText(2622) + weaponPower.Critical, HUDPIECTYPE.Stat_Crit);
			list.Add(item);
		}
		else if (gachapair.GetGachaType() == GACHATYPE.PremiumCurrency)
		{
			HUDPieceDataPair item = new HUDPieceDataPair(Localization.GetText(414), HUDPIECTYPE.PremiumHeading);
			list.Add(item);
			item = new HUDPieceDataPair("x " + gachapair.CountOrIndex, HUDPIECTYPE.PremiumCount);
			list.Add(item);
		}
		else if (gachapair.GetGachaType() == GACHATYPE.PetToken)
		{
			HUDPieceDataPair item = new HUDPieceDataPair(Localization.GetText(423), HUDPIECTYPE.PremiumHeading);
			list.Add(item);
			item = new HUDPieceDataPair("x " + gachapair.Evolution_OrPetTokenCount, HUDPIECTYPE.PetToken);
			list.Add(item);
		}
		return list;
	}
}
