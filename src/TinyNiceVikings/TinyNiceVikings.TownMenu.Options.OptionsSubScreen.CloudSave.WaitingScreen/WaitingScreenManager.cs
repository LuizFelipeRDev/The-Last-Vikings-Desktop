using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine.Localization;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.CloudSave;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.CloudSaveErrorScreen;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.WaitingScreen;

internal class WaitingScreenManager
{
	private CloudSaveState state;

	private float Timer;

	public WaitingScreenManager(ValkyrieWithTextBox valkyriewithtextbox, CloudSaveState cloudsavestate, PersistentNetworkManager persistentnetworkmanager, Player player)
	{
		state = cloudsavestate;
		string text = Localization.GetText(1722);
		if (cloudsavestate == CloudSaveState.WaitingForLoad)
		{
			text = Localization.GetText(1723);
			bool flag = persistentnetworkmanager.loadfromthecloud(player);
		}
		else
		{
			text = Localization.GetText(1724);
			bool flag2 = persistentnetworkmanager.SaveToTheCloud(player);
		}
		valkyriewithtextbox.SetTargetAndText(text, SpeechDirection.RIGHT, new Vector2(100f, 0f), new Vector2(170f, 300f));
		Timer = 0f;
	}

	public bool UpdateWaitingScreenManager(float DeltaTime, Player player)
	{
		bool flag = false;
		Timer += DeltaTime;
		if (Timer > 6f)
		{
			CloudSaveManager.nextcloudsavestate = CloudSaveState.ErrorScreen;
			CloudSaveErrorManager.errortype = ServerRequestErrorType.LocalGamesideTimeOut;
			CloudSaveNetworkManager.errorFromCloudSave = ServerRequestErrorType.LocalGamesideTimeOut;
			CloudSaveErrorManager.stateerrororiginatedfrom = state;
			flag = true;
			CloudSaveNetworkManager.IsWaitingForServer_ForSomethingToDoWthCloudSave = false;
			CloudSaveNetworkManager.IsWaitingToCompleteLoadFromCloud = false;
			CloudSaveNetworkManager.IsWaitingToCompleteSaveToCloud = false;
		}
		if (!flag)
		{
			if (state == CloudSaveState.WaitingForLoad)
			{
				if (!CloudSaveNetworkManager.IsWaitingForServer_ForSomethingToDoWthCloudSave && !CloudSaveNetworkManager.IsWaitingToCompleteLoadFromCloud)
				{
					flag = true;
					if (CloudSaveNetworkManager.errorFromCloudSave == ServerRequestErrorType.NoError_EverythingIsGreat)
					{
						CloudSaveManager.nextcloudsavestate = CloudSaveState.CompareLoadSetUp;
					}
					else
					{
						CloudSaveErrorManager.errortype = CloudSaveNetworkManager.errorFromCloudSave;
						CloudSaveErrorManager.stateerrororiginatedfrom = CloudSaveState.WaitingForLoad;
						CloudSaveManager.nextcloudsavestate = CloudSaveState.ErrorScreen;
					}
				}
			}
			else if (!CloudSaveNetworkManager.IsWaitingForServer_ForSomethingToDoWthCloudSave && !CloudSaveNetworkManager.IsWaitingToCompleteLoadFromCloud)
			{
				flag = true;
				if (CloudSaveNetworkManager.errorFromCloudSave == ServerRequestErrorType.NoError_EverythingIsGreat)
				{
					CloudSaveManager.nextcloudsavestate = CloudSaveState.SaveComplete;
					if (!player.stats.PlayerHasUsedCloudSave)
					{
						player.stats.PlayerHasUsedCloudSave = true;
						player.SaveThisPlayer();
					}
				}
				else
				{
					CloudSaveErrorManager.errortype = CloudSaveNetworkManager.errorFromCloudSave;
					CloudSaveErrorManager.stateerrororiginatedfrom = CloudSaveState.WaitingForLoad;
					CloudSaveManager.nextcloudsavestate = CloudSaveState.ErrorScreen;
				}
			}
		}
		return flag;
	}

	public void DrawWaitingScreenManager(SpriteBatch pointspritebatch)
	{
	}
}
