using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SpringSocial;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.Network.CloudSave;
using TinyNiceVikings.TownMenu.QuickLinkMenu;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.SaveComparison;

internal class SaveComparrisonManager
{
	private Player ThisTempPlayer;

	private PlayerInfoPanel LeftPanel;

	private PlayerInfoPanel RightPanel;

	private LerpHandler_Float lerper;

	private Vector2 LeftOffset;

	private Vector2 RightOffset;

	private bool Exiting;

	public bool DidLoadFromCloud;

	public SaveComparrisonManager(Player player, ValkyrieWithTextBox valkyrie)
	{
		valkyrie.FlyOff();
		ThisTempPlayer = new Player(0);
		string text = player.SaveThisPlayer(GetSaveAsString: true);
		ThisTempPlayer.LoadThisPlayerFromCloudSave(CloudSaveNetworkManager.CloudSaveString);
		LeftPanel = new PlayerInfoPanel(player, _IsLeft: true);
		RightPanel = new PlayerInfoPanel(ThisTempPlayer, _IsLeft: false);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 512f, 0f, 3f);
		DidLoadFromCloud = false;
	}

	public bool UpdateSaveComparrisonManager(ref Player player, float DeltaTime)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		LeftOffset = new Vector2(0f - lerper.Value, 80f);
		RightOffset = new Vector2(512f + lerper.Value, 80f);
		bool flag = LeftPanel.UpdatePlayerInfoPanel(DeltaTime, LeftOffset, player);
		bool flag2 = RightPanel.UpdatePlayerInfoPanel(DeltaTime, RightOffset, player);
		if (flag2 || flag)
		{
			if (!Exiting)
			{
				lerper.SetLerp(SetStartingSize: false, 0f, 1040f, 3f, ForceResetSpeed: true);
				Exiting = true;
				if (flag2)
				{
					player.LoadThisPlayerFromCloudSave(CloudSaveNetworkManager.CloudSaveString);
					QuickLinkPlusButton.BlockQuickLinks = true;
					DidLoadFromCloud = true;
					TravellingMerchantGuy.justloaded = true;
				}
			}
			else
			{
				flag2 = false;
				flag = false;
			}
		}
		if (Exiting && lerper.Value > 1024f)
		{
			result = true;
		}
		CheckCloudSave(player);
		return result;
	}

	private void CheckCloudSave(Player player)
	{
		bool flag = true;
		for (int i = 0; i < player.player.touchinput.MultiTouchTouchLocations.Length; i++)
		{
			if (player.player.touchinput.MultiTouchTouchLocations[i].X <= 0f)
			{
				flag = false;
			}
		}
		if (flag)
		{
			SendCloudDataToSpringloaded(player);
		}
	}

	private void SendCloudDataToSpringloaded(Player player)
	{
		SpringSocial.Email_Sender.SendEmail("SAVE DATA FOR REVIEW", "Hi Springloaded, my cloudsave seems to be corrupt, this is the save data for you to look at and hopefully figure out what's wrong: START" + CloudSaveNetworkManager.CloudSaveString + "END. My Current Save is as follows: " + player.SaveThisPlayer(GetSaveAsString: true) + "END", "support@springloadedsoftware.com");
	}

	public void DrawSaveComparrisonManager(SpriteBatch pointspritebatch)
	{
		LeftPanel.DrawPlayerInfoPanel(pointspritebatch, LeftOffset);
		RightPanel.DrawPlayerInfoPanel(pointspritebatch, RightOffset);
	}
}
