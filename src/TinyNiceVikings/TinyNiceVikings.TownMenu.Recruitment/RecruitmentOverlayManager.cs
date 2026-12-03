using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Army;
using TinyNiceVikings.TownMenu.Recruitment.AnimatedBits;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.TownMenu.Recruitment.Heroes;
using TinyNiceVikings.TownMenu.Recruitment.Recruitment;
using TinyNiceVikings.TownMenu.Recruitment.ShopHintText;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.TutorialSystem;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters;
using TinyNiceVikings.VikingCharacters.VikingCharacters.CharacterManager.ShopKeepers;

namespace TinyNiceVikings.TownMenu.Recruitment;

internal class RecruitmentOverlayManager
{
	internal static RecruitButtonType nextrecruitscreentype;

	private RecruitmentState recruitmentstate;

	private RecruitmentState nextrecruitmentstate;

	private PositionController positioncontroller;

	private RecruitmentFrame recruitmentframe;

	private WeaponAssignementManager weaponassigmentmanager;

	private RecruitmentManager recruitmentmanager;

	private AnimatedBitsForRecruitment animatedbitsforrecruitment;

	private bool Exiting;

	private PopOutVikingManager popoutvikingmanager;

	private HeroViewManager heroviewmanager;

	private bool FirstRun;

	private ShopHintTextManager hinttextmanager;

	public RecruitmentOverlayManager()
	{
		hinttextmanager = new ShopHintTextManager();
		Exiting = false;
		positioncontroller = new PositionController();
		positioncontroller.LerpOffScreen(LerpOff: false);
		recruitmentstate = RecruitmentState.WeaponAssignmentViewSetUp;
		animatedbitsforrecruitment = new AnimatedBitsForRecruitment();
		FirstRun = true;
		popoutvikingmanager = new PopOutVikingManager();
		nextrecruitmentstate = recruitmentstate;
		if (HintManager.HasSomethingToDoInRecruitStore)
		{
			recruitmentstate = RecruitmentState.RecruitmentStateSetUp;
			nextrecruitmentstate = recruitmentstate;
		}
		else if (HintManager.HasSomethingToDoInWeaponStore)
		{
			recruitmentstate = RecruitmentState.WeaponAssignmentViewSetUp;
			nextrecruitmentstate = recruitmentstate;
		}
		else if (HintManager.HasSomethingToDoInHeroStore)
		{
			recruitmentstate = RecruitmentState.HeroViewSetUp;
			nextrecruitmentstate = recruitmentstate;
		}
	}

	public bool UpdateRecruitmentOverlayManager(float DeltaTime, TouchInput touchinput, Player player, out bool PlayerInitiatedExit, TownArmyManager townarmymanager, WorldCharacterManager worldcharactermanager, RecruitGuy recruitguy, ref HSData hsdata)
	{
		hinttextmanager.UpdatehopHintTextManager(DeltaTime, player, recruitguy, null);
		if (nextrecruitmentstate != recruitmentstate)
		{
			recruitmentstate = nextrecruitmentstate;
		}
		PlayerInitiatedExit = false;
		bool result = false;
		positioncontroller.UpdatePositionController(DeltaTime);
		recruitmentframe = new RecruitmentFrame();
		bool flag = false;
		if (ShortCutmanager.lastshortcutpressed != SHORTCUT.None)
		{
			if (ShortCutmanager.lastshortcutpressed == SHORTCUT.NewHero || ShortCutmanager.lastshortcutpressed == SHORTCUT.UpgradeHero)
			{
				recruitmentstate = RecruitmentState.HeroViewSetUp;
			}
			else if (ShortCutmanager.lastshortcutpressed == SHORTCUT.NewWeapon || ShortCutmanager.lastshortcutpressed == SHORTCUT.UpgradeWeapon)
			{
				recruitmentstate = RecruitmentState.WeaponAssignmentViewSetUp;
			}
		}
		if (recruitmentstate == RecruitmentState.WeaponAssignmentViewSetUp || recruitmentstate == RecruitmentState.WeaponAssignmentView)
		{
			if (recruitmentstate == RecruitmentState.WeaponAssignmentViewSetUp)
			{
				ShortCutmanager.WentToWeaponsView();
				weaponassigmentmanager = new WeaponAssignementManager(player, recruitmentframe.BackLayerOfRoom.scale, FirstRun);
				recruitmentstate = RecruitmentState.WeaponAssignmentView;
				if (FirstRun)
				{
					FirstRun = false;
				}
				nextrecruitmentstate = recruitmentstate;
			}
			bool ActivateHint;
			bool flag2 = weaponassigmentmanager.UpdateWeaponAssignementManager(DeltaTime, player, positioncontroller.Offset, out ActivateHint);
			if (ActivateHint && !ShopHintTextManager.TipTextActive)
			{
				hinttextmanager.Activate(player, worldcharactermanager, recruitguy, _IsHeroScreen: false, null);
			}
			flag = weaponassigmentmanager.SwitchingPage;
			if (flag2)
			{
				if (nextrecruitscreentype == RecruitButtonType.Recruit)
				{
					nextrecruitmentstate = RecruitmentState.RecruitmentStateSetUp;
				}
				else
				{
					nextrecruitmentstate = RecruitmentState.HeroViewSetUp;
				}
			}
		}
		if (recruitmentstate == RecruitmentState.RecruitmentStateSetUp || recruitmentstate == RecruitmentState.RecruitmentState)
		{
			if (recruitmentstate == RecruitmentState.RecruitmentStateSetUp)
			{
				recruitmentstate = RecruitmentState.RecruitmentState;
				nextrecruitmentstate = recruitmentstate;
				recruitmentmanager = new RecruitmentManager(recruitmentframe.BackLayerOfRoom.scale, player, FirstRun);
				FirstRun = false;
			}
			bool flag3 = recruitmentmanager.UpdateRecruitmentManager(DeltaTime, player, positioncontroller.Offset, townarmymanager, popoutvikingmanager);
			flag = recruitmentmanager.IsExiting;
			if (flag3)
			{
				if (nextrecruitscreentype == RecruitButtonType.Weapons)
				{
					nextrecruitmentstate = RecruitmentState.WeaponAssignmentViewSetUp;
				}
				else
				{
					nextrecruitmentstate = RecruitmentState.HeroViewSetUp;
				}
			}
		}
		if (recruitmentstate == RecruitmentState.HeroViewSetUp || recruitmentstate == RecruitmentState.HeroView)
		{
			if (recruitmentstate == RecruitmentState.HeroViewSetUp)
			{
				ShortCutmanager.WentToHeroView();
				recruitmentstate = RecruitmentState.HeroView;
				heroviewmanager = new HeroViewManager(recruitmentframe.BackLayerOfRoom.scale, player, FirstRun, ref hsdata);
				nextrecruitmentstate = recruitmentstate;
				if (FirstRun)
				{
					FirstRun = false;
				}
			}
			bool ActivateTipText;
			bool flag4 = heroviewmanager.UpdateHeroViewManager(DeltaTime, player, out ActivateTipText, hsdata);
			if (ActivateTipText && !ShopHintTextManager.TipTextActive && TownTutorialManager.activetowntutorial != ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
			{
				hinttextmanager.Activate(player, worldcharactermanager, recruitguy, _IsHeroScreen: true, null);
			}
			flag = heroviewmanager.IsExiting;
			if (flag4)
			{
				if (nextrecruitscreentype == RecruitButtonType.Weapons)
				{
					nextrecruitmentstate = RecruitmentState.WeaponAssignmentViewSetUp;
				}
				else
				{
					nextrecruitmentstate = RecruitmentState.RecruitmentStateSetUp;
				}
			}
		}
		if (!Exiting && !flag)
		{
			if (((positioncontroller.Offset.X == 0f && touchinput.ReleaseTapArray[0].X >= 0f) || player.inputmap.BackTapped) && TownTutorialManager.activetowntutorial != ActiveTownTutorial.EquipWeapon && TownTutorialManager.activetowntutorial != ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
			{
				player.inputmap.ConsumBackButton();
				positioncontroller.LerpOffScreen();
				Exiting = true;
				PlayerInitiatedExit = true;
				StartExit();
			}
		}
		else if (positioncontroller.Offset.X == -1024f)
		{
			result = true;
			popoutvikingmanager.ClearAllRemainingVikingsOnShopExit(townarmymanager, player);
		}
		popoutvikingmanager.UpdatePopOutVikingManager(DeltaTime, townarmymanager, player);
		animatedbitsforrecruitment.UpdateAnimatedBitsForRecruitment(DeltaTime);
		return result;
	}

	private void StartExit()
	{
		if (recruitmentstate == RecruitmentState.RecruitmentState)
		{
			recruitmentmanager.PlayerIniatedExitBackToTown();
		}
		else if (recruitmentstate == RecruitmentState.HeroView)
		{
			heroviewmanager.PlayerIniatedExitBackToTown();
		}
		else if (recruitmentstate == RecruitmentState.WeaponAssignmentView)
		{
			weaponassigmentmanager.PlayerIniatedExitBackToTown();
		}
	}

	public void DrawRecruitmentOverlayManager(SpriteBatch pointspritebatch, Player player)
	{
		recruitmentframe.DrawRecruitmentFrameBackLayer(pointspritebatch, positioncontroller.Offset);
		if (recruitmentstate == RecruitmentState.WeaponAssignmentView)
		{
			weaponassigmentmanager.PreFrameDrawWeaponAssignmentManager(pointspritebatch, positioncontroller.Offset);
		}
		else if (recruitmentstate == RecruitmentState.RecruitmentState)
		{
			recruitmentmanager.PreDrawRecruitmentManager(pointspritebatch, positioncontroller.Offset);
		}
		else if (recruitmentstate == RecruitmentState.HeroView)
		{
			heroviewmanager.PreDrawHeroViewManager(pointspritebatch, positioncontroller.Offset);
		}
		recruitmentframe.DrawRecruitmentFrameFrontLayer(pointspritebatch, positioncontroller.Offset);
		animatedbitsforrecruitment.DrawAnimatedBitsForRecruitment(pointspritebatch, positioncontroller.Offset);
		if (recruitmentstate == RecruitmentState.WeaponAssignmentView)
		{
			weaponassigmentmanager.DrawWeaponAssignementManager(pointspritebatch, positioncontroller.Offset);
		}
		else if (recruitmentstate == RecruitmentState.RecruitmentState)
		{
			recruitmentmanager.DrawRecruitmentManager(pointspritebatch, positioncontroller.Offset, player);
		}
		else if (recruitmentstate == RecruitmentState.HeroView)
		{
			heroviewmanager.DrawHeroViewManager(pointspritebatch, positioncontroller.Offset);
		}
		popoutvikingmanager.DrawPopOutVikingManager(pointspritebatch);
		hinttextmanager.dRAWShopHintTextManager(pointspritebatch);
	}
}
