using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using TinyNiceVikings.Network;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Credits;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.DeleteSave;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.FaceBookSignIn;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SoundOptions;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Support;
using TinyNiceVikings.TownMenu.Options.owls;
using TinyNiceVikings.TownMenu.QuickLinkMenu;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen;

internal class SubScreenManager
{
	private PixonaManager pixonamanager;

	private CreditsManager creditsmanager;

	private CloudSaveManager cloudsavemanager;

	private OwlButtonType currentscreenmode;

	private FaceBookManager facebookmanager;

	private SoundOptionsManager soundoptionsmanager;

	private LeaderBoardManager leaderboardsmanager;

	public bool IsActive;

	private SupportManager supportmanager;

	private AchievementDisplayManager achievementdisplaymanager;

	private SignInScreenManager signinscreen;

	public SubScreenManager(OwlButtonType screentype, Player player)
	{
		if (FlagSettings.UseNewSignIn && screentype == OwlButtonType.Pixona)
		{
			screentype = OwlButtonType.SignInScreen_New;
		}
		QuickLinkPlusButton.BlockQuickLinks = true;
		IsActive = true;
		MenuPositionHandler.BlockMenuDrag = true;
		currentscreenmode = screentype;
		switch (currentscreenmode)
		{
		case OwlButtonType.CloudSave:
			cloudsavemanager = new CloudSaveManager(player);
			break;
		case OwlButtonType.Credits:
			creditsmanager = new CreditsManager();
			break;
		case OwlButtonType.Facebook:
			facebookmanager = new FaceBookManager(player);
			break;
		case OwlButtonType.Pixona:
			pixonamanager = new PixonaManager(player);
			break;
		case OwlButtonType.SoundOptions:
			soundoptionsmanager = new SoundOptionsManager(player);
			break;
		case OwlButtonType.Support:
			supportmanager = new SupportManager();
			break;
		case OwlButtonType.Leaderboards:
			leaderboardsmanager = new LeaderBoardManager(player);
			break;
		case OwlButtonType.Achievements:
			achievementdisplaymanager = new AchievementDisplayManager(player);
			break;
		case OwlButtonType.SignInScreen_New:
			signinscreen = new SignInScreenManager(player);
			break;
		case OwlButtonType.SkipToTownFromValhalla:
		case OwlButtonType.Count:
		case OwlButtonType.None:
			break;
		}
	}

	public bool UpdateSubScreenManager(float DeltaTime, TouchInput touchinput, out bool StartedExit, ref Player player, PersistentNetworkManager persistentnetworkmanager)
	{
		bool flag = false;
		StartedExit = false;
		switch (currentscreenmode)
		{
		case OwlButtonType.CloudSave:
			flag = cloudsavemanager.UpdateCloudSaveManager(DeltaTime, out StartedExit, ref player, persistentnetworkmanager);
			break;
		case OwlButtonType.Credits:
			flag = creditsmanager.UpdateCreditsManager(player, DeltaTime, out StartedExit);
			break;
		case OwlButtonType.Facebook:
			flag = facebookmanager.UpdateFaceBookManager(touchinput, DeltaTime, out StartedExit, player);
			break;
		case OwlButtonType.Pixona:
			flag = pixonamanager.UpdatePixonaManager(touchinput, DeltaTime, out StartedExit, player);
			break;
		case OwlButtonType.SoundOptions:
			flag = soundoptionsmanager.UpdateSoundOptionsManager(touchinput, DeltaTime, out StartedExit, player);
			break;
		case OwlButtonType.Support:
			flag = supportmanager.UpdateSupportManager(player, DeltaTime, out StartedExit);
			break;
		case OwlButtonType.Leaderboards:
			flag = leaderboardsmanager.UpdateLeaderBoardManager(player, DeltaTime, out StartedExit);
			break;
		case OwlButtonType.Achievements:
			flag = achievementdisplaymanager.UpdateAchievementDisplayManager(DeltaTime, out StartedExit, player);
			break;
		case OwlButtonType.SignInScreen_New:
			flag = signinscreen.UpdateSignInScreenManager(DeltaTime, player, out StartedExit);
			break;
		}
		if (flag)
		{
			player.socialData.CheckHasAccountToRegisterWithServer();
			IsActive = false;
			MenuPositionHandler.BlockMenuDrag = false;
			QuickLinkPlusButton.BlockQuickLinks = false;
		}
		return flag;
	}

	public void DrawSubScreenManager(SpriteBatch pointspritebatch)
	{
		switch (currentscreenmode)
		{
		case OwlButtonType.Pixona:
			pixonamanager.DrawPixonaManager(pointspritebatch);
			break;
		case OwlButtonType.CloudSave:
			cloudsavemanager.DrawCloudSaveManager(pointspritebatch);
			break;
		case OwlButtonType.Credits:
			creditsmanager.DrawCreditsManager(pointspritebatch);
			break;
		case OwlButtonType.Facebook:
			facebookmanager.DrawFaceBookManager(pointspritebatch);
			break;
		case OwlButtonType.SoundOptions:
			soundoptionsmanager.DrawSoundOptionsManager(pointspritebatch);
			break;
		case OwlButtonType.Support:
			supportmanager.DrawSupportManager(pointspritebatch);
			break;
		case OwlButtonType.Leaderboards:
			leaderboardsmanager.DrawLeaderBoardManager(pointspritebatch);
			break;
		case OwlButtonType.Achievements:
			achievementdisplaymanager.DrawAchievementDisplayManager(pointspritebatch);
			break;
		case OwlButtonType.SignInScreen_New:
			signinscreen.DrawSignInScreenManager(pointspritebatch);
			break;
		case OwlButtonType.SkipToTownFromValhalla:
		case OwlButtonType.Count:
		case OwlButtonType.None:
			break;
		}
	}
}
