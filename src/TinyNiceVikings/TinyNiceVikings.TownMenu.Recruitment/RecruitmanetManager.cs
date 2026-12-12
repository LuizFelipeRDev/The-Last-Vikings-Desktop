using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Army;
using TinyNiceVikings.TownMenu.BoatYard;
using TinyNiceVikings.TownMenu.HeadingsManager;
using TinyNiceVikings.TownMenu.PotionTavern;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.TownMenu.TextBoxBuutons;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.TownMenu.World.MainLayer;
using TinyNiceVikings.TutorialSystem;
using TinyNiceVikings.VikingCharacters;
using TinyNiceVikings.VikingCharacters.CharacterManager.Hero;
using TinyNiceVikings.VikingCharacters.VikingCharacters.CharacterManager.ShopKeepers;
using TinyNiceVikings.VikingCharacters.VillagePeople.BarLady;

namespace TinyNiceVikings.TownMenu.Recruitment;

internal class RecruitmanetManager
{
	private bool OverlayIsActive;

	private RecruitmentOverlayManager recruitmentoverlay;

	private RecruitGuy recruitguy;

	private BarLady barlady;

	private bool StoreIsOpen;

	private BoatYardTutorialHintManager Exclamaitionmanager;

	private BoatYardTutorialHintManager PetStoreExclamaitionmanager;

	private PotionTavernManager potionmanager;

	public RecruitmanetManager(Player player)
	{
		potionmanager = new PotionTavernManager();
		if (HintManager.ShowHintAboveRecruitmentShop)
		{
			Exclamaitionmanager = new BoatYardTutorialHintManager(SHOPTYPE.RecruitStore);
		}
		if (player.stats.TotalRaidsAttempted > 1)
		{
			StoreIsOpen = true;
		}
		else
		{
			StoreIsOpen = false;
		}
		bool storeIsOpen = player.petinventory.IsShopOpen(player);
		OverlayIsActive = false;
		recruitguy = new RecruitGuy(StoreIsOpen);
		barlady = new BarLady(storeIsOpen);
	}

	public void KillSpeech()
	{
		recruitguy.KillSpeech();
		barlady.KillSpeech();
	}

	public void UpdateRecruitmanetManager(TouchInput touchinput, float DeltaTime, Player player, HeroManager heromanager, TownArmyManager townarmymanager, WorldCharacterManager worldcharactermanager, WorldManager_Menu worldmanager, ref HSData hsdata)
	{
		recruitguy.UpdateRecruitGuy(DeltaTime, player);
		barlady.UpdateBarLady(DeltaTime);
		potionmanager.UpdatePotionTavernManager(worldmanager, player, DeltaTime, heromanager, barlady, recruitguy);
		if (!OverlayIsActive && StoreIsOpen && !PotionTavernManager.PlayerIsInPotionShop)
		{
			bool flag = TownShopFocusManager.ConsumeRequest(TownShopKind.TownHubWeaponHut);
			if (heromanager.LastButtonPressed == ButtonType.Yes)
			{
				flag = true;
			}
			if (ShortCutmanager.lastshortcutpressed != SHORTCUT.None && (ShortCutmanager.lastshortcutpressed == SHORTCUT.NewHero || ShortCutmanager.lastshortcutpressed == SHORTCUT.NewWeapon || ShortCutmanager.lastshortcutpressed == SHORTCUT.UpgradeWeapon || ShortCutmanager.lastshortcutpressed == SHORTCUT.UpgradeHero) && Math.Abs(Sengine.WorldOriginandScale.X - Sengine.TargetWorldOriginandScale.X) < 30f)
			{
				flag = true;
			}
			if (touchinput.ReleaseTapArray[0].X >= 0f)
			{
				Vector2 touchPoint = RenderMath.TranslateScreenSpaceToWorldSpace(touchinput.ReleaseTapArray[0]);
				if (MathStuff.CheckPointCollision(CollisionFromCentre: true, new Vector2(RecruitmentAndWeaponHut.HutXLoc, SceneData.FloorHeight - (float)RecruitmentAndWeaponHut.HutRect.Height * SceneData.PixelScale * 0.5f), SceneData.PixelScale, RecruitmentAndWeaponHut.HutRect.Width, RecruitmentAndWeaponHut.HutRect.Height, touchPoint))
				{
					flag = true;
				}
			}
			if (HintManager.ShowHintAboveRecruitmentShop)
			{
				if (Exclamaitionmanager == null)
				{
					Exclamaitionmanager = new BoatYardTutorialHintManager(SHOPTYPE.RecruitStore);
				}
				Exclamaitionmanager.UpdateBoatYardTutorialHintManager(DeltaTime);
			}
			if (HintManager.ShowHintAbovePetShop)
			{
				if (PetStoreExclamaitionmanager == null)
				{
					PetStoreExclamaitionmanager = new BoatYardTutorialHintManager(SHOPTYPE.PetStore);
				}
				PetStoreExclamaitionmanager.UpdateBoatYardTutorialHintManager(DeltaTime);
			}
			if (flag)
			{
				OverlayIsActive = true;
				MenuPositionHandler.BlockMenuDrag = true;
				ScreenHeadingManager.ForceOffScreen = true;
				recruitmentoverlay = new RecruitmentOverlayManager();
				barlady.EnterShop();
				recruitguy.EnterShop();
				heromanager.EnterShop();
			}
		}
		if (OverlayIsActive)
		{
			bool PlayerInitiatedExit = false;
			if (recruitmentoverlay.UpdateRecruitmentOverlayManager(DeltaTime, touchinput, player, out PlayerInitiatedExit, townarmymanager, worldcharactermanager, recruitguy, ref hsdata))
			{
				player.SaveThisPlayer();
				MenuPositionHandler.BlockMenuDrag = false;
				OverlayIsActive = false;
				ScreenHeadingManager.ForceOnScreen = true;
				barlady.ExitShop(player);
				recruitguy.ExitShop();
				heromanager.ExitShop();
				HintManager.CheckWeaponsShop(player);
			}
			if (PlayerInitiatedExit)
			{
				heromanager.StopTalking();
				recruitguy.KillSpeech();
			}
		}
	}

	public void DrawRecruitmanetManager(SpriteBatch pointspritebatch, Player player)
	{
		if (HintManager.ShowHintAboveRecruitmentShop && Exclamaitionmanager != null)
		{
			Exclamaitionmanager.DrawBoatYardTutorialHintManager(pointspritebatch);
		}
		if (HintManager.ShowHintAbovePetShop && PetStoreExclamaitionmanager != null)
		{
			PetStoreExclamaitionmanager.DrawBoatYardTutorialHintManager(pointspritebatch);
		}
		if (!PotionTavernManager.PlayerIsInPotionShop)
		{
			barlady.DrawBarLady(pointspritebatch);
		}
		if (OverlayIsActive)
		{
			recruitmentoverlay.DrawRecruitmentOverlayManager(pointspritebatch, player);
		}
		recruitguy.DrawRecruitGuy(pointspritebatch);
		potionmanager.DrawPotionTavernManager(pointspritebatch);
		if (PotionTavernManager.PlayerIsInPotionShop)
		{
			barlady.DrawBarLady(pointspritebatch);
		}
	}
}
