using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Events.PartyManagement;
using TinyNiceVikings.Events.PreBattleDisplay.MainPage;
using TinyNiceVikings.Events.RewardsScreen;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Events.PreBattleDisplay;

internal class PreBattleDisplayManager
{
	private EventMainPage eventmainpage;

	private PartyManagementManager partymanagement;

	private EventTitle eventtitle;

	private PreBattleButtons buttons;

	private EventStatusDisplay eventstatus;

	private RewardsScreenManager rewardsscreenmanager;

	private bool ShowingRewardsOrParty;

	private bool ShowingParty;

	private ScoreManager scoremanager;

	private Vector2 RewardsOffset;

	private bool TryingToForceExitRewards;

	public PreBattleDisplayManager(Player player, EventHolder eventholder)
	{
		TryingToForceExitRewards = false;
		scoremanager = new ScoreManager();
		MenuCameraManager.SetZoomOriginForMenu();
		MenuCameraManager.SetCameraForLogoScreen();
		eventmainpage = new EventMainPage(player, eventholder);
		ShowingRewardsOrParty = false;
		RewardsOffset = Vector2.Zero;
	}

	public void StartExit()
	{
	}

	public void UpdatePreBattleDisplayManager(float DeltaTime, Player player, out bool PressedBack, out bool PressedPlay, EventHolder eventholder)
	{
		scoremanager.UpdateScoreManager(player, eventmainpage.CurrentPage);
		bool ForceReset = false;
		bool GoToPartyPage = false;
		eventmainpage.UpdateEventMainPage(DeltaTime, player, out PressedBack, out PressedPlay, eventholder, out var GoToRewardsPage, ShowingRewardsOrParty, RewardsOffset, out ForceReset, out GoToPartyPage);
		if (!ShowingRewardsOrParty)
		{
			if (GoToRewardsPage)
			{
				ShowingRewardsOrParty = true;
				ShowingParty = false;
				rewardsscreenmanager = new RewardsScreenManager(player, eventholder, eventmainpage.CurrentPage);
			}
			else if (GoToPartyPage)
			{
				ShowingRewardsOrParty = true;
				ShowingParty = true;
			}
		}
		if (ForceReset && ShowingRewardsOrParty)
		{
			if (rewardsscreenmanager.Verifying)
			{
				if (rewardsscreenmanager.verifyrewardscreen.ShowingGacha)
				{
					TryingToForceExitRewards = true;
				}
				else
				{
					ShowingRewardsOrParty = false;
					RewardsOffset = Vector2.Zero;
				}
			}
			else
			{
				ShowingRewardsOrParty = false;
				RewardsOffset = Vector2.Zero;
			}
		}
		if (TryingToForceExitRewards)
		{
			if (rewardsscreenmanager.Verifying)
			{
				if (!rewardsscreenmanager.verifyrewardscreen.ShowingGacha)
				{
					TryingToForceExitRewards = false;
					ShowingRewardsOrParty = false;
					RewardsOffset = Vector2.Zero;
				}
			}
			else
			{
				TryingToForceExitRewards = false;
				ShowingRewardsOrParty = false;
				RewardsOffset = Vector2.Zero;
			}
		}
		if (ShowingRewardsOrParty)
		{
			if (rewardsscreenmanager.UpdateRewardsScreenManager(DeltaTime, player))
			{
				eventmainpage.ComebackAfterRewardsScreen(player);
				ShowingRewardsOrParty = false;
			}
			RewardsOffset = new Vector2(rewardsscreenmanager.XOffset, 0f);
		}
	}

	public void DrawPreBattleDisplayManager(SpriteBatch pointspritebatch)
	{
		MenuManager.worldmanager.DrawWorldManager(pointspritebatch, eventmainpage.SidewaysOffset + RewardsOffset);
		eventmainpage.DrawEventMainPage(pointspritebatch, RewardsOffset, ShowingRewardsOrParty);
		if (ShowingRewardsOrParty)
		{
			rewardsscreenmanager.DrawRewardsScreenManager(pointspritebatch);
		}
	}
}
