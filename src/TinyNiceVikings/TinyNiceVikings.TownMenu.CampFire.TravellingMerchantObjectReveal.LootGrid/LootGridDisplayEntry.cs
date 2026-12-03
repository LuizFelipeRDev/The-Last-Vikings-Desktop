using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Pets.InGame;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.LootGrid;

internal class LootGridDisplayEntry
{
	private GashaponMiniFrame minifreame;

	private ItemGFX itemgfx;

	private HackSilver hacksilver;

	public Vector2 Location;

	private MiniFrameTextHandler taxthandler;

	public LootGridDisplayEntry(GashaponCategories gachaponCategory, GachaGen gachagen, bool IsWeapon, bool IsHero, Vector2Int HeroOrWeaponInfo, Player player, HSData hsdata, bool IsFromIAP)
	{
		if (!IsWeapon && !IsHero)
		{
			switch (gachaponCategory)
			{
			case GashaponCategories.PC:
				hacksilver = new HackSilver(4f);
				break;
			case GashaponCategories.LootDrop:
			{
				GachaPair gachaPair2 = new GachaPair();
				gachaPair2.loottype = gachagen.loottypedrop;
				gachaPair2.SetGachaType(GACHATYPE.Resource);
				itemgfx = new ItemGFX(gachaPair2);
				break;
			}
			case GashaponCategories.Gold:
			{
				GachaPair gachaPair = new GachaPair();
				gachaPair.loottype = LootType.Gold;
				gachaPair.SetGachaType(GACHATYPE.Gold);
				gachagen.MoneyCount = gachagen.LootCount;
				gachagen.LootCount = 0;
				itemgfx = new ItemGFX(gachaPair);
				break;
			}
			}
			taxthandler = new MiniFrameTextHandler(gachaponCategory, gachagen);
			taxthandler.RevealActivated();
			taxthandler.SwicthScaleForIAP(DoNotSwitchLowerSting: true);
		}
		else
		{
			GachaPair gachaPair3 = new GachaPair();
			if (IsHero)
			{
				gachaPair3.CountOrIndex = HeroOrWeaponInfo.X;
				if (IsFromIAP)
				{
					gachaPair3.SetHeroType(player, hsdata, DropLocation.HyperPremium);
				}
				else
				{
					gachaPair3.SetHeroType(player, hsdata, DropLocation.EventReward);
				}
				gachaPair3.SetGachaType(GACHATYPE.Hero);
				itemgfx = new ItemGFX(gachaPair3);
			}
			else
			{
				gachaPair3.SetGachaType(GACHATYPE.Weapon);
				gachaPair3.CountOrIndex = HeroOrWeaponInfo.X;
				itemgfx = new ItemGFX(gachaPair3);
			}
			taxthandler = new MiniFrameTextHandler(gachaPair3);
			taxthandler.RevealActivated();
			taxthandler.SwicthScaleForIAP(DoNotSwitchLowerSting: true);
		}
		if (itemgfx != null)
		{
			itemgfx.TargetScale = 3f;
		}
	}

	public void ForceToPet(PETTYPE pet, int TokenCount)
	{
		GachaPair gachaPair = new GachaPair();
		gachaPair.SetGachaType(GACHATYPE.PetToken);
		gachaPair.Evolution_OrPetTokenCount = TokenCount;
		gachaPair.loottype = LootType.Pet;
		gachaPair.Weapon_Or_Hero_Or_Pet_Level = (int)pet;
		itemgfx = new ItemGFX(gachaPair);
		itemgfx.TargetScale *= 0.5f;
		taxthandler.ForceToPet();
	}

	public void UpdateLootGridDisplayEntry(float DeltaTime)
	{
		if (hacksilver != null)
		{
			hacksilver.UpdateHackSilver(DeltaTime);
		}
		else
		{
			itemgfx.updateItemGFX(DeltaTime);
		}
		taxthandler.UpdateMiniFrameTextHandler(DeltaTime);
	}

	public void DrawLootGridDisplayEntry(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (hacksilver != null)
		{
			hacksilver.DrawHackSilver(pointspritebatch, Offset + Location);
		}
		else
		{
			itemgfx.DrawItemGFX(pointspritebatch, Location + Offset);
		}
		taxthandler.DrawMiniFrameTextHandler(pointspritebatch, Offset + Location, 1f);
	}
}
