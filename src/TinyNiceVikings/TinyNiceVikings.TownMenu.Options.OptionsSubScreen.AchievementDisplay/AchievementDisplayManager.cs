using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.HeadingsManager;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay.AchievementsSubSCreen;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay.SignInToGC;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay;

internal class AchievementDisplayManager
{
	private bool Exiting;

	private float Pause;

	private AchivementGrid achievementgrid;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private CheevsCancelButton cancelbtn;

	private SignInToGCManager signintogcmanager;

	private int SelectedIndex;

	private AchievementSubscreenDisplayManager subscreenmanager;

	public AchievementDisplayManager(Player player)
	{
		player.achievements.ScrubAllAchievements(player);
		subscreenmanager = new AchievementSubscreenDisplayManager();
		cancelbtn = new CheevsCancelButton();
		Pause = 0.5f;
		ScreenHeadingManager.ForceOffScreen = true;
		Exiting = false;
		Pause = 0.5f;
		MenuCameraManager.SetCameraForCredits();
		achievementgrid = new AchivementGrid(player);
		SelectedIndex = -1;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		Offset = new Vector2(0f, lerper.Value);
		signintogcmanager = new SignInToGCManager();
	}

	public bool UpdateAchievementDisplayManager(float DeltaTime, out bool StartedExit, Player player)
	{
		bool result = false;
		StartedExit = false;
		bool flag = false;
		if (Pause > 0f)
		{
			Pause -= DeltaTime;
		}
		else
		{
			lerper.UpdateLerpHandler(DeltaTime);
			Offset = new Vector2(0f, lerper.Value);
			int num = achievementgrid.UpdateAchivementGrid(player, DeltaTime, Offset + subscreenmanager.SubScreenOffset);
			if (num != -1)
			{
				SelectedIndex = num;
				subscreenmanager.ActivateSubSCreen(SelectedIndex, player);
			}
			subscreenmanager.UpdateAchievementSubscreenDisplayManager(DeltaTime, player, Offset);
			if (subscreenmanager.ClaimedSomething)
			{
				subscreenmanager.ClaimedSomething = false;
				achievementgrid.ResetStatuses(player);
			}
			flag = cancelbtn.UpdateCheevsCancelButton(Offset + subscreenmanager.SubScreenOffset, DeltaTime, player);
			signintogcmanager.UpdateSignInToGCManager(Offset + subscreenmanager.SubScreenOffset, DeltaTime, player, Exiting);
		}
		if (flag && !Exiting)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
			signintogcmanager.ExitScreen();
			StartedExit = true;
			ScreenHeadingManager.ForceOnScreen = true;
			Exiting = true;
			MenuCameraManager.SetCameraForCredits(StartShowingCredits: false);
		}
		if (Exiting && lerper.Value < -1000f)
		{
			result = true;
		}
		return result;
	}

	public void DrawAchievementDisplayManager(SpriteBatch pointspritebatch)
	{
		achievementgrid.DrawAchivementGrid(pointspritebatch, Offset + subscreenmanager.SubScreenOffset);
		cancelbtn.DrawCheevsCancelButton(pointspritebatch, Offset + subscreenmanager.SubScreenOffset);
		signintogcmanager.DrawSignInToGCManager(pointspritebatch, Offset + subscreenmanager.SubScreenOffset);
		subscreenmanager.DrawAchievementSubscreenDisplayManager(pointspritebatch, Offset);
	}
}
