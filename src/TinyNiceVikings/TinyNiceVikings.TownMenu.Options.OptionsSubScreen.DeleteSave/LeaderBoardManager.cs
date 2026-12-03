using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network.Leaderboard;
using TinyNiceVikings.TownMenu.HeadingsManager;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.LeaderboardView.LeaderBoardModeSelection;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.LeaderboardView.LeaderBoardTableDisplay;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.DeleteSave;

internal class LeaderBoardManager
{
	private bool StartedExit;

	private bool Exiting;

	private TableDisplayHandler tabledisplay;

	private UITextButton BackButton;

	private LerpHandler_Float BackButtonLerper;

	private ModeSelectButtonManager modeselectbuttonmanager;

	private LEADERBOARDTYPE leaderbardtypeshowing;

	public LeaderBoardManager(Player player)
	{
		leaderbardtypeshowing = LEADERBOARDTYPE.Friends;
		modeselectbuttonmanager = new ModeSelectButtonManager();
		ScreenHeadingManager.ForceOffScreen = true;
		MenuCameraManager.SetCameraForCredits();
		tabledisplay = new TableDisplayHandler(player, leaderbardtypeshowing);
		BackButton = ButtonGetter.GetBackButton();
		BackButton.vLocation.Y += 40f;
		BackButtonLerper = new LerpHandler_Float();
		BackButtonLerper.SetLerp(SetStartingSize: true, -512f, 0f, 2f);
		if (player.livestats.Friendleaderboardentries == null || player.livestats.Friendleaderboardentries.Count == 0)
		{
			player.livestats.WaitingForFriendsLeaderBoards = true;
			tabledisplay.WAITING_ForleaderboardsToDownload = true;
		}
	}

	public bool UpdateLeaderBoardManager(Player player, float DeltaTime, out bool StartedExitNow)
	{
		bool flag = false;
		StartedExitNow = false;
		StartedExit = false;
		tabledisplay.UpdateTableDisplayHandler(DeltaTime, leaderbardtypeshowing, player);
		BackButtonLerper.UpdateLerpHandler(DeltaTime);
		bool flag2 = BackButton.IsClicked(player.player.touchinput, new Vector2(BackButtonLerper.Value, 0f));
		if (player.inputmap.BackTapped && BackButtonLerper.Value == 0f)
		{
			flag2 = true;
			player.inputmap.ConsumBackButton();
		}
		if (modeselectbuttonmanager.UpdateModeSelectButtonManager(DeltaTime, player, leaderbardtypeshowing))
		{
			if (leaderbardtypeshowing == LEADERBOARDTYPE.Friends)
			{
				leaderbardtypeshowing = LEADERBOARDTYPE.AllPlayers;
			}
			else if (leaderbardtypeshowing == LEADERBOARDTYPE.AllPlayers)
			{
				leaderbardtypeshowing = LEADERBOARDTYPE.WorldBest;
			}
			else if (leaderbardtypeshowing == LEADERBOARDTYPE.WorldBest)
			{
				leaderbardtypeshowing = LEADERBOARDTYPE.Friends;
			}
			tabledisplay.Switch(leaderbardtypeshowing, player);
		}
		if (!Exiting && flag2)
		{
			modeselectbuttonmanager.Exit();
			StartedExitNow = true;
			StartedExit = true;
			tabledisplay.StartExit();
			Exiting = true;
			MenuCameraManager.SetCameraForCredits(StartShowingCredits: false);
			if (flag)
			{
			}
			BackButtonLerper.SetLerp(SetStartingSize: false, 0f, -512f, 3f);
		}
		if (Exiting && BackButtonLerper.Value < -500f)
		{
			flag = true;
			ScreenHeadingManager.ForceOnScreen = true;
		}
		return flag;
	}

	public void DrawLeaderBoardManager(SpriteBatch pointspritebatch)
	{
		tabledisplay.DrawTableDisplayHandler(pointspritebatch);
		BackButton.DrawButton(pointspritebatch, new Vector2(BackButtonLerper.Value, 0f) + modeselectbuttonmanager.SlidingOffset);
		modeselectbuttonmanager.DrawModeSelectButtonManager(pointspritebatch);
	}
}
