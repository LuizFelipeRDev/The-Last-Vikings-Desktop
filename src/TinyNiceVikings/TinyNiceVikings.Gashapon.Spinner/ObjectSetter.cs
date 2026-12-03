using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Gashapon.GachaRevealScreen.Spinner;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.GenericUI.UIData;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Gashapon.Spinner;

internal class ObjectSetter : GameObject
{
	private static float FrameTime = 0.066f;

	private int ItemToBeWon;

	private float Timer;

	private GashaponCategories Gachacategory;

	private int PreviousRandomIndex;

	private bool HasStoppedCycling;

	private bool OverrideRecruitWithWeapon;

	private bool UseInternalTexture;

	private Texture2D UseThisTexture;

	private HackSilver hacksilver;

	private HeroSoulSpinner herosoulspinner;

	private bool IsHeroSoul;

	private bool soulactive;

	private AnimatedGameObject Pet;

	public ObjectSetter(GashaponCategories category, GachaGen gachagen)
	{
		HasStoppedCycling = false;
		Gachacategory = category;
		SetAllColours(0f, 0f, 0f);
		SetAlpha(AlphaTargetOnly: false, 0f, 0.7f, 0.7f);
		scale = SceneData.PixelScale;
		if (category == GashaponCategories.Gold)
		{
			ItemToBeWon = (int)gachagen.moneydroptype;
		}
		else if (category == GashaponCategories.LootDrop || category == GashaponCategories.PVPBattle)
		{
			ItemToBeWon = (int)gachagen.loottypedrop;
		}
		else
		{
			switch (category)
			{
			case GashaponCategories.Recruits:
				SetRecruits(gachagen);
				break;
			case GashaponCategories.PC:
				hacksilver = new HackSilver(scale);
				break;
			case GashaponCategories.LandBattle_HeroeAndPets:
				LandBattleRectangleGetter.PlayerGotHero = false;
				LandBattleRectangleGetter.PlayerGotPetToken = false;
				LandBattleRectangleGetter.PlayerGotRecruits = false;
				if (gachagen.RecruitCount > 0)
				{
					gachagen.GiveWeapon = false;
					SetRecruits(gachagen);
					LandBattleRectangleGetter.PlayerGotRecruits = true;
				}
				else if (gachagen.herofound != HEROTYPE.None)
				{
					ItemToBeWon = (int)gachagen.herofound;
					LandBattleRectangleGetter.PlayerGotHero = true;
					if (gachagen.HeroIsHeroStone)
					{
						herosoulspinner = new HeroSoulSpinner(gachagen.Souls, IsSmallFastVersionForGacha: true);
						IsHeroSoul = true;
					}
				}
				else
				{
					ItemToBeWon = (int)gachagen.pettypefound;
					LandBattleRectangleGetter.PlayerGotPetToken = true;
				}
				LandBattleRectangleGetter.SetUpLandBattleRectangleGetter(gachagen.GetLandBattleSpecialIndex(), ref scale);
				break;
			}
		}
		if (category == GashaponCategories.PVPBattle)
		{
			ItemToBeWon = (int)gachagen.pvpdrop;
		}
	}

	private void SetRecruits(GachaGen gachagen)
	{
		ItemToBeWon = (int)gachagen.recruitdrop;
		if (gachagen.GiveWeapon)
		{
			ItemToBeWon = (int)gachagen.FoundWeapon;
			OverrideRecruitWithWeapon = true;
		}
	}

	public void ForceStop(bool isForIAP = false)
	{
		HasStoppedCycling = true;
		SetColours(TargetColoursOnly: true, 0f, 0f, 0f, 0f, 1f, 1f, 1f);
		SetAllColours(1f, 1f, 1f);
		GetRectangle(ForceToFinalRectangle: true);
		if (isForIAP)
		{
			scale *= 1.5f;
			if (hacksilver != null)
			{
				hacksilver.SetScale(hacksilver.scale * 1.5f);
			}
		}
		if (IsHeroSoul)
		{
			soulactive = true;
			herosoulspinner.StartTransition();
		}
	}

	public void UpdateObjectSetter(float DeltaTime, bool ActivateNow)
	{
		if (Pet != null)
		{
			Pet.UpdateAnimation(DeltaTime);
		}
		if (ActivateNow)
		{
			ForceStop();
		}
		if (!HasStoppedCycling)
		{
			Timer += DeltaTime;
			if (Timer > FrameTime)
			{
				Timer -= FrameTime;
				if (Timer > FrameTime)
				{
					Timer = 0f;
				}
				GetRectangle();
			}
		}
		else
		{
			UpdateColours(DeltaTime);
			if (IsHeroSoul && herosoulspinner.UpdateHeroSoulSpinner(DeltaTime))
			{
				SetAlpha(AlphaTargetOnly: true, 0.5f, 1f, 0f);
			}
		}
		if (hacksilver != null)
		{
			hacksilver.UpdateHackSilver(DeltaTime);
		}
	}

	public void DrawObjectSetter(SpriteBatch pointspritebatch, Vector2 ParentMiniFramePosition)
	{
		if (hacksilver != null)
		{
			hacksilver.DrawHackSilver(pointspritebatch, ParentMiniFramePosition);
		}
		else if (Pet != null)
		{
			Pet.Draw(pointspritebatch, UseThisTexture, ParentMiniFramePosition + new Vector2(0f, FlashingAlpha.Medium.fAlpha * 8f - 4f));
		}
		else if (UseInternalTexture)
		{
			Draw(pointspritebatch, UseThisTexture, ParentMiniFramePosition);
		}
		else if (OverrideRecruitWithWeapon)
		{
			Draw(pointspritebatch, AssetContainer.SpriteSheet2, ParentMiniFramePosition);
		}
		else if (Gachacategory == GashaponCategories.LandBattle_HeroeAndPets)
		{
			Draw(pointspritebatch, LandBattleRectangleGetter.CurrentTexture, ParentMiniFramePosition);
		}
		else
		{
			Draw(pointspritebatch, AssetContainer.UISheet, ParentMiniFramePosition);
		}
		if (IsHeroSoul)
		{
			herosoulspinner.DrawHeroSoulSpinner(pointspritebatch, ParentMiniFramePosition);
		}
	}

	private void GetRectangle(bool ForceToFinalRectangle = false)
	{
		if (scale < SceneData.PixelScale)
		{
			scale = SceneData.PixelScale;
		}
		switch (Gachacategory)
		{
		case GashaponCategories.Gold:
		{
			int previousRandomIndex2 = PreviousRandomIndex;
			while (previousRandomIndex2 == PreviousRandomIndex)
			{
				PreviousRandomIndex = Game1.Rnd.Next(0, 4);
			}
			if (ForceToFinalRectangle)
			{
				PreviousRandomIndex = ItemToBeWon;
			}
			DrawRect = GashaponData.GetDrawRectForGoldDrop((MoneyDrop)PreviousRandomIndex);
			SetDrawOriginToCentre();
			break;
		}
		case GashaponCategories.LootDrop:
		{
			int previousRandomIndex4 = PreviousRandomIndex;
			while (previousRandomIndex4 == PreviousRandomIndex)
			{
				PreviousRandomIndex = Game1.Rnd.Next(0, 4);
			}
			if (ForceToFinalRectangle)
			{
				PreviousRandomIndex = ItemToBeWon;
			}
			if (PreviousRandomIndex == 25)
			{
				UseInternalTexture = true;
				Weapon weapon = Weapon.Atgeir;
				int Farmes = 0;
				float FrameRate = 0f;
				DrawRect = PetData.GetPetAnimation(PETTYPE.Wolf, ref Farmes, ref FrameRate, ref UseThisTexture, ref weapon);
				Pet = new AnimatedGameObject();
				Pet.SetUpAnimation(DrawRect, Farmes, StartOnRandomFrame: true, FrameRate, FrameRate, Game1.Rnd);
				Pet.SetDrawOriginToCentre();
				Pet.scale = 2f;
			}
			else
			{
				DrawRect = GashaponData.GetDrawRectForGashapon((LootType)PreviousRandomIndex);
			}
			SetDrawOriginToCentre();
			break;
		}
		case GashaponCategories.Recruits:
		{
			int previousRandomIndex3 = PreviousRandomIndex;
			while (previousRandomIndex3 == PreviousRandomIndex)
			{
				if (OverrideRecruitWithWeapon)
				{
					PreviousRandomIndex = Game1.Rnd.Next(0, 32);
				}
				else
				{
					PreviousRandomIndex = Game1.Rnd.Next(0, 4);
				}
			}
			if (ForceToFinalRectangle)
			{
				PreviousRandomIndex = ItemToBeWon;
			}
			if (!OverrideRecruitWithWeapon)
			{
				DrawRect = GashaponData.GetDrawRectForRecruit((RecruitDrop)PreviousRandomIndex);
			}
			else
			{
				DrawRect = WeaponData.GetWeaponRect((Weapon)PreviousRandomIndex);
			}
			SetDrawOriginToCentre();
			break;
		}
		case GashaponCategories.PVPBattle:
		{
			int previousRandomIndex = PreviousRandomIndex;
			while (previousRandomIndex == PreviousRandomIndex)
			{
				PreviousRandomIndex = Game1.Rnd.Next(0, 5);
			}
			if (ForceToFinalRectangle)
			{
				PreviousRandomIndex = ItemToBeWon;
			}
			DrawRect = GashaponData.GetDrawRectForPVPDrop((PVPDrop)PreviousRandomIndex);
			SetDrawOriginToCentre();
			break;
		}
		case GashaponCategories.PC:
			DrawRect = new Rectangle(0, 0, 1, 1);
			break;
		case GashaponCategories.LandBattle_HeroeAndPets:
			DrawRect = LandBattleRectangleGetter.GetLatestLandBattleRectangle(ref PreviousRandomIndex, ForceToFinalRectangle, ref scale);
			SetDrawOriginToCentre();
			break;
		case GashaponCategories.Weapons:
		case GashaponCategories.Count:
			break;
		}
	}
}
