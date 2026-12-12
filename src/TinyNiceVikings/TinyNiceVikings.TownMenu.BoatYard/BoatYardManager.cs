using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.TownMenu.HeadingsManager;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.TownMenu.TextBoxBuutons;
using TinyNiceVikings.TownMenu.World.MainLayer;
using TinyNiceVikings.TutorialSystem;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters;
using TinyNiceVikings.VikingCharacters.CharacterManager.Hero;
using TinyNiceVikings.VikingCharacters.CharacterManager.ShopKeepers;

namespace TinyNiceVikings.TownMenu.BoatYard;

internal class BoatYardManager
{
	internal static bool OverlayIsActive;

	private BoatYardOverlayManager boatyardoverlay;

	private BoatYardGuy boatyardguy;

	private bool ShopIsOpen;

	private BoatYardTutorialHintManager boatyardtutorialhintmanager;

	public BoatYardManager(Player player)
	{
		if (player.stats.TotalRaidsAttempted > 0)
		{
			ShopIsOpen = true;
		}
		else
		{
			ShopIsOpen = false;
		}
		OverlayIsActive = false;
		boatyardguy = new BoatYardGuy(ShopIsOpen, player);
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop || HintManager.ShowHintAboveBoatShop)
		{
			boatyardtutorialhintmanager = new BoatYardTutorialHintManager();
			player.annalyicsSaveFlags.SwipedToBoatShop();
		}
	}

	public void KillSpeech()
	{
		boatyardguy.KillSpeech();
	}

	public void UpdateBoatYardManager(TouchInput touchinput, float DeltaTime, Player player, HeroManager heromanager, WorldCharacterManager worldcharactermanager)
	{
		boatyardguy.UpdateBoatYardGuy(DeltaTime);
		bool flag = TownShopFocusManager.ConsumeRequest(TownShopKind.BoatYardBoatHouse);
		if (!OverlayIsActive && ShopIsOpen)
		{
			if (heromanager.LastButtonPressed == ButtonType.Yes)
			{
				flag = true;
			}
			if (ShortCutmanager.lastshortcutpressed != SHORTCUT.None && (ShortCutmanager.lastshortcutpressed == SHORTCUT.BuyBoat || ShortCutmanager.lastshortcutpressed == SHORTCUT.BuySeat) && Math.Abs(Sengine.WorldOriginandScale.X - Sengine.TargetWorldOriginandScale.X) < 30f)
			{
				flag = true;
			}
			if (touchinput.ReleaseTapArray[0].X >= 0f)
			{
				Vector2 touchPoint = RenderMath.TranslateScreenSpaceToWorldSpace(touchinput.ReleaseTapArray[0]);
				if (MathStuff.CheckPointCollision(CollisionFromCentre: true, new Vector2(BoatyardHouse.BoatHouseLocation.X, SceneData.FloorHeight - (float)BoatyardHouse.BoatHouseRect.Height * SceneData.PixelScale * 0.5f), SceneData.PixelScale, RecruitmentAndWeaponHut.HutRect.Width, BoatyardHouse.BoatHouseRect.Height, touchPoint))
				{
					flag = true;
				}
			}
			if (flag)
			{
				ShortCutmanager.EnterBoatShop();
				OverlayIsActive = true;
				MenuPositionHandler.BlockMenuDrag = true;
				ScreenHeadingManager.ForceOffScreen = true;
				boatyardoverlay = new BoatYardOverlayManager(player);
				boatyardguy.ActivateRoomView();
				heromanager.EnterShop();
			}
			if ((TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop || HintManager.ShowHintAboveBoatShop) && boatyardtutorialhintmanager != null)
			{
				boatyardtutorialhintmanager.UpdateBoatYardTutorialHintManager(DeltaTime);
			}
		}
		if (OverlayIsActive)
		{
			if (boatyardoverlay.UpdateBoatYardOverlayManager(DeltaTime, touchinput, player, out var PlayerInitiatedExit, boatyardguy, worldcharactermanager))
			{
				MenuPositionHandler.BlockMenuDrag = false;
				OverlayIsActive = false;
				boatyardguy.ExitShop(player);
				ScreenHeadingManager.ForceOnScreen = true;
				heromanager.ExitShop();
			}
			if (PlayerInitiatedExit)
			{
				heromanager.StopTalking();
				HintManager.CheckBoatShop(player);
			}
		}
	}

	public void DrawBoatYardManager(SpriteBatch pointspritebatch)
	{
		if (OverlayIsActive)
		{
			boatyardoverlay.DrawBoatYardOverlayManager(pointspritebatch);
		}
		else if ((TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop || HintManager.ShowHintAboveBoatShop) && boatyardtutorialhintmanager != null)
		{
			boatyardtutorialhintmanager.DrawBoatYardTutorialHintManager(pointspritebatch);
		}
		boatyardguy.DrawBoatYardGuy(pointspritebatch);
	}
}
