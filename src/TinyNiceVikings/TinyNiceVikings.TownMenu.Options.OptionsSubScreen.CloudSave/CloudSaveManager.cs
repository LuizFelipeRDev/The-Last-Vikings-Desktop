using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using Spring.Comms;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.Network;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.CloudSaveErrorScreen;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.ConfirmComplete;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.ConfirmLoadOrSave;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.LoadConfirmOrCancel;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.NoSignedIn;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.SaveComparison;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.Save_Or_Load;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.SpringCenterCloudSave;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.WaitingScreen;
using TinyNiceVikings.TownMenu.QuickLinkMenu;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave;

internal class CloudSaveManager
{
	private bool Exiting;

	private CloudSaveState cloudsavestate;

	internal static CloudSaveState nextcloudsavestate;

	private SaveOfLoadScreenManager SelectSaveOrLoadmanager;

	private WaitingScreenManager waitingscreenmanager;

	private ConfirmLoadOrSaveManager confirmloadorsavemanager;

	private ValkyrieWithTextBox valkyrie;

	private CloudSaveErrorManager cloudsaveerrormanager;

	private CLoudConfirmationManager confirmManager;

	private string VikingsID;

	public bool CloudSaveAvailable;

	private NotSignedInManager notsignedinmanager;

	private SaveComparrisonManager savecomparemanager;

	private LoadConfirmOrCancelManager loadconfirmmanager;

	private SC_CloudManager sc_cloudmanager;

	public CloudSaveManager(Player player)
	{
		VikingsID = player.socialData.GetThisUID(SocialType.Vikings_UID, out CloudSaveAvailable);
		valkyrie = new ValkyrieWithTextBox("  ", new Vector2(800f, 1200f), new Vector2(100f, 200f), SpeechDirection.RIGHT, new Vector2(100f, 0f));
		SelectSaveOrLoadmanager = new SaveOfLoadScreenManager(valkyrie);
		cloudsavestate = CloudSaveState.SelectSaveOrLoad;
		nextcloudsavestate = cloudsavestate;
		MenuCameraManager.SetCameraForCredits();
		if (!CloudSaveAvailable)
		{
			cloudsavestate = CloudSaveState.NotSignedIn;
			nextcloudsavestate = cloudsavestate;
			notsignedinmanager = new NotSignedInManager(valkyrie);
		}
	}

	public bool UpdateCloudSaveManager(float DeltaTime, out bool StartedExit, ref Player player, PersistentNetworkManager persistentnetworkmanager)
	{
		bool flag = false;
		StartedExit = false;
		valkyrie.UpdateValkyrieWithTextBox(DeltaTime);
		if (cloudsavestate == CloudSaveState.NotSignedIn)
		{
			StartedExit = notsignedinmanager.UpdateNotSignedInManager(player, valkyrie, DeltaTime);
			if (Exiting && notsignedinmanager.ExitNow)
			{
				flag = true;
			}
		}
		if (cloudsavestate == CloudSaveState.SelectSaveOrLoad)
		{
			StartedExit = SelectSaveOrLoadmanager.UpdateSaveOfLoadScreenManager(player, DeltaTime);
			if (Exiting && SelectSaveOrLoadmanager.ExitNow)
			{
				flag = true;
			}
			else if (SelectSaveOrLoadmanager.ExitNow)
			{
				cloudsavestate = nextcloudsavestate;
				confirmloadorsavemanager = new ConfirmLoadOrSaveManager(cloudsavestate, valkyrie);
			}
		}
		if (cloudsavestate == CloudSaveState.ConfirmSave && confirmloadorsavemanager.UpdateConfirmLoadOrSaveManager(DeltaTime, player))
		{
			if (nextcloudsavestate == CloudSaveState.SelectSaveOrLoad)
			{
				SelectSaveOrLoadmanager = new SaveOfLoadScreenManager(valkyrie);
				cloudsavestate = nextcloudsavestate;
			}
			else
			{
				cloudsavestate = nextcloudsavestate;
				waitingscreenmanager = new WaitingScreenManager(valkyrie, cloudsavestate, persistentnetworkmanager, player);
			}
		}
		if (cloudsavestate == CloudSaveState.WaitingForSave && waitingscreenmanager.UpdateWaitingScreenManager(DeltaTime, player))
		{
			cloudsavestate = nextcloudsavestate;
			if (nextcloudsavestate == CloudSaveState.ErrorScreen)
			{
				cloudsaveerrormanager = new CloudSaveErrorManager(CloudSaveState.WaitingForSave, valkyrie);
			}
			else
			{
				confirmManager = new CLoudConfirmationManager(valkyrie, cloudsavestate);
			}
		}
		if (cloudsavestate == CloudSaveState.SaveComplete)
		{
			flag = confirmManager.UpdateCLoudConfirmationManager(DeltaTime, player, out StartedExit);
		}
		if (cloudsavestate == CloudSaveState.ConfirmLoad && confirmloadorsavemanager.UpdateConfirmLoadOrSaveManager(DeltaTime, player))
		{
			if (nextcloudsavestate == CloudSaveState.SelectSaveOrLoad)
			{
				SelectSaveOrLoadmanager = new SaveOfLoadScreenManager(valkyrie);
				cloudsavestate = CloudSaveState.SelectSaveOrLoad;
			}
			else
			{
				cloudsavestate = nextcloudsavestate;
				waitingscreenmanager = new WaitingScreenManager(valkyrie, cloudsavestate, persistentnetworkmanager, player);
			}
		}
		if (cloudsavestate == CloudSaveState.WaitingForLoad && waitingscreenmanager.UpdateWaitingScreenManager(DeltaTime, player))
		{
			cloudsavestate = nextcloudsavestate;
			if (nextcloudsavestate == CloudSaveState.ErrorScreen)
			{
				cloudsaveerrormanager = new CloudSaveErrorManager(CloudSaveState.WaitingForLoad, valkyrie);
			}
		}
		if (cloudsavestate == CloudSaveState.CompareLoad || cloudsavestate == CloudSaveState.CompareLoadSetUp)
		{
			if (cloudsavestate == CloudSaveState.CompareLoadSetUp)
			{
				confirmManager = new CLoudConfirmationManager(valkyrie, cloudsavestate);
				cloudsavestate = CloudSaveState.CompareLoad;
			}
			if (confirmManager.UpdateCLoudConfirmationManager(DeltaTime, player, out var _))
			{
				cloudsavestate = CloudSaveState.ConfirmLoad_WithComparison;
				savecomparemanager = new SaveComparrisonManager(player, valkyrie);
			}
		}
		if (cloudsavestate == CloudSaveState.ConfirmLoad_WithComparison && savecomparemanager.UpdateSaveComparrisonManager(ref player, DeltaTime))
		{
			loadconfirmmanager = new LoadConfirmOrCancelManager(savecomparemanager.DidLoadFromCloud, valkyrie);
			cloudsavestate = CloudSaveState.LoadFromCloudFinalScreen;
		}
		if (cloudsavestate == CloudSaveState.LoadFromCloudFinalScreen)
		{
			flag = loadconfirmmanager.UpdateLoadConfirmOrCancelManager(DeltaTime, player, valkyrie, out StartedExit);
			if (StartedExit && savecomparemanager.DidLoadFromCloud)
			{
				StartedExit = false;
			}
			if (flag && savecomparemanager.DidLoadFromCloud)
			{
				flag = false;
				DoCloudSaveEvent(player);
			}
		}
		if (cloudsavestate == CloudSaveState.ErrorScreen && cloudsaveerrormanager.UpdateCloudSaveErrorManager(player, DeltaTime))
		{
			SelectSaveOrLoadmanager = new SaveOfLoadScreenManager(valkyrie);
			cloudsavestate = CloudSaveState.SelectSaveOrLoad;
		}
		if (cloudsavestate == CloudSaveState.GC_CloudsaveSetUp)
		{
			sc_cloudmanager = new SC_CloudManager(player, valkyrie);
			cloudsavestate = CloudSaveState.GC_Cloudsave;
		}
		if (cloudsavestate == CloudSaveState.GC_Cloudsave)
		{
			bool flag2 = sc_cloudmanager.UpdateSC_CloudManager(DeltaTime, player, valkyrie);
			if (flag2 && sc_cloudmanager.DidLoadFromCloud)
			{
				player.LoadThisPlayerFromCloudSave(sc_cloudmanager.NewCloudSaveString);
				DoCloudSaveEvent(player);
			}
			else if (flag2 && !Exiting)
			{
				StartedExit = true;
				flag = true;
			}
		}
		if (!Exiting & StartedExit)
		{
			StartedExit = true;
			MenuCameraManager.SetCameraForCredits(StartShowingCredits: false);
			Exiting = true;
		}
		return flag;
	}

	private void DoCloudSaveEvent(Player player)
	{
		if (Game1.nextgamestate != GameState.SplashSetUp)
		{
			player.SaveThisPlayer();
			TravellingMerchantGuy.justloaded = true;
			Game1.nextgamestate = GameState.SplashSetUp;
			Game1.IsLoadingNewGameFromCloudSave = true;
			Game1.screenfade.BeginFade(FadeToBlack: true);
			QuickLinkPlusButton.BlockQuickLinks = false;
		}
	}

	public void DrawCloudSaveManager(SpriteBatch pointspritebatch)
	{
		if (cloudsavestate == CloudSaveState.NotSignedIn)
		{
			notsignedinmanager.DrawNotSignedInManager(pointspritebatch);
		}
		else if (cloudsavestate == CloudSaveState.SelectSaveOrLoad)
		{
			SelectSaveOrLoadmanager.DrawSaveOfLoadScreenManager(pointspritebatch);
		}
		else if (cloudsavestate == CloudSaveState.ConfirmSave)
		{
			confirmloadorsavemanager.DRawConfirmLoadOrSaveManager(pointspritebatch);
		}
		else if (cloudsavestate == CloudSaveState.GC_Cloudsave)
		{
			sc_cloudmanager.DrawSC_CloudManager(pointspritebatch);
		}
		else if (cloudsavestate != CloudSaveState.WaitingForSave)
		{
			if (cloudsavestate == CloudSaveState.SaveComplete)
			{
				confirmManager.DRawCLoudConfirmationManager(pointspritebatch);
			}
			else if (cloudsavestate == CloudSaveState.ConfirmLoad)
			{
				confirmloadorsavemanager.DRawConfirmLoadOrSaveManager(pointspritebatch);
			}
			else if (cloudsavestate != CloudSaveState.WaitingForLoad)
			{
				if (cloudsavestate == CloudSaveState.CompareLoad)
				{
					confirmManager.DRawCLoudConfirmationManager(pointspritebatch);
				}
				else if (cloudsavestate == CloudSaveState.ConfirmLoad_WithComparison)
				{
					savecomparemanager.DrawSaveComparrisonManager(pointspritebatch);
				}
				else if (cloudsavestate == CloudSaveState.LoadFromCloudFinalScreen)
				{
					loadconfirmmanager.DrawLoadConfirmOrCancelManager(pointspritebatch);
				}
				else if (cloudsavestate == CloudSaveState.ErrorScreen)
				{
					cloudsaveerrormanager.DrawCloudSaveErrorManager(pointspritebatch);
				}
			}
		}
		valkyrie.DrawValkyrieWithTextBox(pointspritebatch);
	}
}
