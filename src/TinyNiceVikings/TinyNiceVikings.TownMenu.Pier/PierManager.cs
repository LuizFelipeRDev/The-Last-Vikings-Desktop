using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Camera;
using SEngine.Input;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.TownMenu.TextBoxBuutons;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters.CharacterManager.Hero;
using TinyNiceVikings.VikingCharacters.VillagePeople.PierGuy;

namespace TinyNiceVikings.TownMenu.Pier;

internal class PierManager
{
	private PierUIManager uimanaeger;

	public PierBoatManager boatmanager;

	private bool RaidAnimationPlaying;

	private PierGuy pierguy;

	private TransitionToRaid transitiontoRaid;

	internal static bool ReturningFromRaid = false;

	internal static bool ShowingPierFrechFromRaid = false;

	public PierManager(Player player)
	{
		RaidAnimationPlaying = false;
		boatmanager = new PierBoatManager(player);
		uimanaeger = new PierUIManager(player);
		pierguy = new PierGuy(player);
		ShortCutmanager.ReachedPier();
		player.annalyicsSaveFlags.SwippedAwayFromBoatShop();
		player.annalyicsSaveFlags.reachedPierAfterWeaponTutorial();
	}

	public void KillSpeech()
	{
		pierguy.KillSpeech();
	}

	public void ResetFromRouteSelection(Player player, HeroManager heromanager)
	{
		uimanaeger = new PierUIManager(player);
		menuStateManager.menustate = MenuState.Pier;
		heromanager.SetNewLocation(MenuState.BoatYard, MenuState.Pier, player);
		heromanager.LastButtonPressed = ButtonType.None;
		MenuPositionHandler.BlockMenuDrag = false;
		RaidAnimationPlaying = false;
	}

	public bool UpdatePierManager(float DeltaTime, TouchInput touchinput, HeroManager heromanager, out bool PlayerInitiatedStart, ref Vector2 BoatPositionInWorldSpace, Player player)
	{
		PlayerInitiatedStart = false;
		bool result = false;
		boatmanager.UpdateBoatManager(DeltaTime);
		bool flag = uimanaeger.UpdatePierUIManager(DeltaTime, player, RaidAnimationPlaying, heromanager, pierguy);
		bool boatRequested = TownShopFocusManager.ConsumeRequest(TownShopKind.PierBoat);
		if (!flag)
		{
			flag = boatmanager.CheckTaps(touchinput) || boatRequested;
			if (flag && (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipWeapon || TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle || GameFlags.GetBlockDialogueButtons()))
			{
				flag = false;
				if (GameFlags.GetBlockDialogueButtons() && TownTutorialManager.activetowntutorial == ActiveTownTutorial.GoToFirstLandBattle)
				{
					GameFlags.SetBlockDialogueButtons(SetToThis: false);
					flag = true;
				}
			}
			if (GameTutorialChecker.GameTutorialState == GameTutorialState.TeachRowing && player.stats.TutorialProgress < 5)
			{
				flag = false;
			}
		}
		if (menuStateManager.menustate == MenuState.ReturnFromRaid && flag)
		{
			flag = false;
		}
		if (!RaidAnimationPlaying && flag)
		{
			PlayerInitiatedStart = true;
			RaidAnimationPlaying = true;
			transitiontoRaid = new TransitionToRaid();
			boatmanager.ZoomOutToShowStartOfRaid();
			PierGuy.StopTalkingNow = true;
			if (player.herostatusinfo.PrimarySelectedHeroID != 0)
			{
				heromanager.StopUsingButtonTextAndSayOtherText(PierGuyContextText.GetPlayerText0());
			}
		}
		if (RaidAnimationPlaying)
		{
			CameraManager.SetZoomOriginToExactLocation(new Vector2(512f, 714f));
			result = transitiontoRaid.UpdateTransitionToRaid(DeltaTime, boatmanager, player);
		}
		pierguy.UpdatePierGuy(DeltaTime, player);
		BoatPositionInWorldSpace = boatmanager.boat.BoatPosition + boatmanager.boat.boatosciallator.BoatOffset;
		return result;
	}

	public void DrawPierManager(SpriteBatch pointspritebatch)
	{
		boatmanager.DrawBoatManager(pointspritebatch);
		uimanaeger.DrawPierUIManager(pointspritebatch, RaidAnimationPlaying);
		pierguy.DrawPierGuy(pointspritebatch);
		if (!RaidAnimationPlaying)
		{
		}
	}
}
