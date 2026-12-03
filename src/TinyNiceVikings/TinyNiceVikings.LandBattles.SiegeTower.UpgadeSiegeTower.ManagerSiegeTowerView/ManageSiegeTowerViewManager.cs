using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LandBattles.LevlledButtons;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.HeroView;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.HeroAssign;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusAndUpgradesPage;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.RecruitView;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.StrategistView;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.TrainingView;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView;

internal class ManageSiegeTowerViewManager
{
	private SiregeTowerOverlayFrame overlayframe;

	private SiegeTowerMainPage siegetowerupgradespage;

	private SiegeTowerPage currentsigetowerpage;

	private SiegeTowerPage NextSiegeTowerPage;

	private SiegeTowerPage Previouspagebeforeheroassign;

	private TrainingViewManager trainingviewmanager;

	private RecruitViewManager recruitviewmanager;

	private StrategicViewManager strategicviewmanager;

	private HeroViewManager heroviewmanager;

	private LandBattleHeroAssignManager heroassignments;

	private bool Exiting;

	public bool Active;

	internal static LevellButtonType GetSiegeTowerPageToLevellButtonType(SiegeTowerPage towerpage)
	{
		LevellButtonType result = LevellButtonType.None;
		switch (towerpage)
		{
		case SiegeTowerPage.Training:
			result = LevellButtonType.SiegeTower_TrainTroops;
			break;
		case SiegeTowerPage.Strategists:
			result = LevellButtonType.SiegeTower_MoreBarSpeed;
			break;
		case SiegeTowerPage.Heroes:
			result = LevellButtonType.SiegeTower_MoreHeroes;
			break;
		case SiegeTowerPage.Troops:
			result = LevellButtonType.SiegeTower_MoreRecruits;
			break;
		}
		return result;
	}

	public ManageSiegeTowerViewManager(Player player)
	{
		overlayframe = new SiregeTowerOverlayFrame(748f, new Vector2(0f, 7f));
		overlayframe.LerpOn();
		currentsigetowerpage = SiegeTowerPage.SummarySetUp;
		Exiting = false;
		Active = true;
	}

	public void StartRaid()
	{
		overlayframe.LerpOn(LerpOn: false);
		Active = false;
	}

	public bool UpdateManageSiegeTowerViewManager(float DeltaTime, Player player, ref HSData hsdata)
	{
		overlayframe.UpdateSiregeTowerOverlayFrame(DeltaTime);
		if (Exiting && overlayframe.Offset.X < -50f && NextSiegeTowerPage != SiegeTowerPage.None)
		{
			currentsigetowerpage = NextSiegeTowerPage;
			Exiting = false;
			if (currentsigetowerpage == SiegeTowerPage.SummarySetUp)
			{
				overlayframe.LerpOn();
			}
			else
			{
				overlayframe.LerpOn(LerpOn: true, SiregeTowerOverlayFrame.MaxLerpOn);
			}
		}
		bool ResetFromPurchase;
		if (currentsigetowerpage == SiegeTowerPage.SummarySetUp || currentsigetowerpage == SiegeTowerPage.Summary)
		{
			if (currentsigetowerpage == SiegeTowerPage.SummarySetUp)
			{
				siegetowerupgradespage = new SiegeTowerMainPage(player);
				currentsigetowerpage = SiegeTowerPage.Summary;
				overlayframe.SetHeading(Localization.GetText(739));
			}
			SiegeTowerPage towerpage = siegetowerupgradespage.UpdateSiegeTowerMainPage(DeltaTime, player, new Vector2(overlayframe.Offset.X - 512f, 0f));
			CheckExit(towerpage);
		}
		else if (currentsigetowerpage == SiegeTowerPage.TroopsSetUp || currentsigetowerpage == SiegeTowerPage.Troops)
		{
			if (currentsigetowerpage == SiegeTowerPage.TroopsSetUp)
			{
				currentsigetowerpage = SiegeTowerPage.Troops;
				recruitviewmanager = new RecruitViewManager(player);
				overlayframe.SetHeading(Localization.GetText(740));
			}
			bool exit = recruitviewmanager.UpdateRecruitViewManager(DeltaTime, new Vector2(overlayframe.Offset.X - SiregeTowerOverlayFrame.MaxLerpOn, 0f), player, out ResetFromPurchase);
			if (ResetFromPurchase)
			{
				exit = false;
				recruitviewmanager = new RecruitViewManager(player, Flash: true);
			}
			CheckExitFromSubPage(exit);
		}
		else if (currentsigetowerpage == SiegeTowerPage.HeroesSetUp || currentsigetowerpage == SiegeTowerPage.Heroes)
		{
			if (currentsigetowerpage == SiegeTowerPage.HeroesSetUp)
			{
				currentsigetowerpage = SiegeTowerPage.Heroes;
				heroviewmanager = new HeroViewManager(player);
				overlayframe.SetHeading(Localization.GetText(741));
			}
			bool PressedHeroView = false;
			bool exit2 = heroviewmanager.UpdateHeroViewManager(DeltaTime, new Vector2(overlayframe.Offset.X - SiregeTowerOverlayFrame.MaxLerpOn, 0f), player, out ResetFromPurchase, out PressedHeroView);
			if (ResetFromPurchase)
			{
				exit2 = false;
				heroviewmanager = new HeroViewManager(player, Flash: true);
			}
			if (PressedHeroView && !ResetFromPurchase)
			{
				CheckSwitchToHeroView(PressedHeroView);
			}
			CheckExitFromSubPage(exit2);
		}
		else if (currentsigetowerpage == SiegeTowerPage.StrategistsSetUp || currentsigetowerpage == SiegeTowerPage.Strategists)
		{
			if (currentsigetowerpage == SiegeTowerPage.StrategistsSetUp)
			{
				currentsigetowerpage = SiegeTowerPage.Strategists;
				strategicviewmanager = new StrategicViewManager(player);
				overlayframe.SetHeading(Localization.GetText(742));
			}
			bool exit3 = strategicviewmanager.UpdateStrategicViewManager(DeltaTime, new Vector2(overlayframe.Offset.X - SiregeTowerOverlayFrame.MaxLerpOn, 0f), player, out ResetFromPurchase);
			if (ResetFromPurchase)
			{
				exit3 = false;
				strategicviewmanager = new StrategicViewManager(player, Flash: true);
			}
			CheckExitFromSubPage(exit3);
		}
		else if (currentsigetowerpage == SiegeTowerPage.TrainingSetUp || currentsigetowerpage == SiegeTowerPage.Training)
		{
			if (currentsigetowerpage == SiegeTowerPage.TrainingSetUp)
			{
				currentsigetowerpage = SiegeTowerPage.Training;
				trainingviewmanager = new TrainingViewManager(player);
				overlayframe.SetHeading(Localization.GetText(743));
			}
			bool exit4 = trainingviewmanager.UpdateTrainingViewManager(DeltaTime, new Vector2(overlayframe.Offset.X - SiregeTowerOverlayFrame.MaxLerpOn, 0f), player, out ResetFromPurchase);
			if (ResetFromPurchase)
			{
				exit4 = false;
				trainingviewmanager = new TrainingViewManager(player, Flash: true);
			}
			CheckExitFromSubPage(exit4);
		}
		else if (currentsigetowerpage == SiegeTowerPage.HeroAssignSetUp || currentsigetowerpage == SiegeTowerPage.HeroAssign)
		{
			if (currentsigetowerpage == SiegeTowerPage.HeroAssignSetUp)
			{
				currentsigetowerpage = SiegeTowerPage.HeroAssign;
				heroassignments = new LandBattleHeroAssignManager(player, ref hsdata, IsBoatArmy: false);
			}
			bool clickedBack = heroassignments.UpdateLandBattleHeroAssignManager(player, DeltaTime, hsdata);
			CheckExitHeroView(clickedBack, player);
		}
		bool result = false;
		if (currentsigetowerpage == SiegeTowerPage.FullExit)
		{
			result = true;
		}
		return result;
	}

	private void CheckExitHeroView(bool ClickedBack, Player player)
	{
		if (ClickedBack && !Exiting)
		{
			Exiting = true;
			player.SaveThisPlayer();
			SiegeTowerManager.BlockLandBattleRaidButton = true;
			overlayframe.LerpOn(LerpOn: false);
			NextSiegeTowerPage = Previouspagebeforeheroassign;
			if (NextSiegeTowerPage == SiegeTowerPage.SummarySetUp)
			{
				SiegeTowerManager.BlockLandBattleRaidButton = false;
			}
		}
	}

	private void CheckSwitchToHeroView(bool ClickedUpgradeHero)
	{
		if (ClickedUpgradeHero && !Exiting)
		{
			Exiting = true;
			SiegeTowerManager.BlockLandBattleRaidButton = true;
			overlayframe.LerpOn(LerpOn: false);
			NextSiegeTowerPage = SiegeTowerPage.HeroAssignSetUp;
			if (currentsigetowerpage == SiegeTowerPage.Heroes)
			{
				Previouspagebeforeheroassign = SiegeTowerPage.HeroesSetUp;
			}
			else
			{
				Previouspagebeforeheroassign = SiegeTowerPage.SummarySetUp;
			}
		}
	}

	private void CheckExitFromSubPage(bool Exit)
	{
		if (Exit)
		{
			CheckExit(SiegeTowerPage.SummarySetUp);
		}
	}

	private void CheckExit(SiegeTowerPage towerpage)
	{
		if (towerpage != SiegeTowerPage.None && !Exiting && Active)
		{
			overlayframe.LerpOn(LerpOn: false);
			Exiting = true;
			NextSiegeTowerPage = towerpage;
			if (towerpage == SiegeTowerPage.HeroAssignSetUp)
			{
				Previouspagebeforeheroassign = SiegeTowerPage.SummarySetUp;
			}
			if (towerpage != SiegeTowerPage.SummarySetUp)
			{
				SiegeTowerManager.BlockLandBattleRaidButton = true;
			}
			else
			{
				SiegeTowerManager.BlockLandBattleRaidButton = false;
			}
		}
	}

	public void DrawManageSiegeTowerViewManager(SpriteBatch pointspritebatch)
	{
		if (currentsigetowerpage != SiegeTowerPage.HeroAssign)
		{
			overlayframe.DrawSiegeTowerOverlayFrame(pointspritebatch);
		}
		if (currentsigetowerpage == SiegeTowerPage.Summary)
		{
			siegetowerupgradespage.DrawSiegeTowerMainPage(pointspritebatch, new Vector2(overlayframe.Offset.X - 512f, 0f));
		}
		else if (currentsigetowerpage == SiegeTowerPage.Troops)
		{
			recruitviewmanager.DrawRecruitViewManager(pointspritebatch, new Vector2(overlayframe.Offset.X - SiregeTowerOverlayFrame.MaxLerpOn, 0f));
		}
		else if (currentsigetowerpage == SiegeTowerPage.Heroes)
		{
			heroviewmanager.DrawHeroViewManager(pointspritebatch, new Vector2(overlayframe.Offset.X - SiregeTowerOverlayFrame.MaxLerpOn, 0f));
		}
		else if (currentsigetowerpage == SiegeTowerPage.Strategists)
		{
			strategicviewmanager.DrawStrategicViewManager(pointspritebatch, new Vector2(overlayframe.Offset.X - SiregeTowerOverlayFrame.MaxLerpOn, 0f));
		}
		else if (currentsigetowerpage == SiegeTowerPage.Training)
		{
			trainingviewmanager.DrawTrainingViewManager(pointspritebatch, new Vector2(overlayframe.Offset.X - SiregeTowerOverlayFrame.MaxLerpOn, 0f));
		}
		else if (currentsigetowerpage == SiegeTowerPage.HeroAssign)
		{
			heroassignments.DrawLandBattleHeroAssignManager(pointspritebatch, new Vector2(overlayframe.Offset.X - SiregeTowerOverlayFrame.MaxLerpOn, 0f));
		}
	}
}
