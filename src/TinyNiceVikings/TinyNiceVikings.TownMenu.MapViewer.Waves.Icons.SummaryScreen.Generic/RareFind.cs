using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon.PetG;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

internal class RareFind : GameObject
{
	public bool IsLocked;

	private Texture2D texture;

	public bool ACtive;

	private RFRarityBar raritybar;

	private bool IsPet;

	public RareFind(Weapon weapon, Player player)
	{
		ACtive = true;
		scale = 2f * Sengine.ScreenRationReductionMultiplier.Y;
		DrawRect = WeaponData.GetWeaponRect(weapon);
		if (player.inventory.weaponsInventory.WeaponInventoryStatus[(int)weapon].NumberHeldInReserve > -1)
		{
			IsLocked = false;
		}
		else
		{
			SetLocked();
		}
		texture = AssetContainer.SpriteSheet2;
		raritybar = new RFRarityBar(weapon);
	}

	public RareFind(HEROTYPE hero, Player player, ref HSData hsdata)
	{
		raritybar = new RFRarityBar(hero, ref hsdata);
		texture = AssetContainer.PeopleSheet;
		DrawRect = HeroData.GetHeroPortraitRectangle(hero, ref texture);
		if (player.herostatusinfo.herostatuses[(int)hero].Getherocollectedstatus() == HeroCollectedState.Found_And_Alive)
		{
			IsLocked = false;
		}
		else if (player.herostatusinfo.herostatuses[(int)hero].Getherocollectedstatus() == HeroCollectedState.NeverBeenFound)
		{
			SetLocked();
		}
		else
		{
			IsLocked = false;
			SetAllColours(0.5f, 0.5f, 0.5f);
		}
		ACtive = true;
	}

	public RareFind(PetGachaData pettype, Player player)
	{
		raritybar = new RFRarityBar(pettype);
		IsPet = true;
		texture = AssetContainer.PeopleSheet;
		int Farmes = 0;
		float FrameRate = 0f;
		Weapon weapon = Weapon.Atgeir;
		DrawRect = PetData.GetPetAnimation(pettype.pettype, ref Farmes, ref FrameRate, ref texture, ref weapon);
		if (player.petinventory.petstatuses[(int)pettype.pettype].GetUnlcoked())
		{
			IsLocked = false;
		}
		else
		{
			SetLocked();
		}
		ACtive = true;
	}

	public RareFind(PETTYPE pettoken)
	{
		ACtive = true;
	}

	private void SetLocked()
	{
		SetAllColours(0f, 0f, 0f);
		SetAlpha(0.6f);
		IsLocked = true;
	}

	public void SetLocation(int ID)
	{
		int num = 5;
		int num2 = ID % num;
		int num3 = ID / num;
		float num4 = 70f;
		vLocation = new Vector2((float)num2 * num4, num3 * 70);
		vLocation.X -= num4 * ((float)num - 1f) * 0.5f;
		SetDrawOriginToCentre();
		scale = 2f;
		if (IsPet)
		{
			scale = 3f;
		}
		vLocation.Y -= 30f;
	}

	public void UpdateRareFind()
	{
	}

	public void DrawRareFind(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (ACtive)
		{
			Draw(pointspritebatch, texture, Offset);
			raritybar.DrawRFRarityBar(Offset + vLocation, pointspritebatch);
		}
	}
}
