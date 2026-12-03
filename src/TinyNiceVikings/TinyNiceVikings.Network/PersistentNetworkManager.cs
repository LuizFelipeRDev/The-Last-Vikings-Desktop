using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Network.CloudSave;
using TinyNiceVikings.Network.Message_Manager;
using TinyNiceVikings.Network.PVP_Manager;

namespace TinyNiceVikings.Network;

internal class PersistentNetworkManager
{
	private MessageManager messagemanager;

	private CloudSaveNetworkManager cloudavemanager;

	public NetworkPVPManager networkpvpManager;

	internal static bool GetEvent;

	private EventRequestManager eventrequestmanager;

	private SocialRequestManager socialrequestmanager;

	private PartyRequestManager partyrequestmanager;

	public PersistentNetworkManager(Player player)
	{
		GetEvent = false;
		messagemanager = new MessageManager(player);
		cloudavemanager = new CloudSaveNetworkManager();
		eventrequestmanager = new EventRequestManager();
		socialrequestmanager = new SocialRequestManager();
		partyrequestmanager = new PartyRequestManager();
	}

	public void UpdatePersistentNetworkManager(Player player, ref EventHolder eventholder)
	{
		if (CloudSaveNetworkManager.ForceCloudSave && player.socialData.HasPixonaID)
		{
			SaveToTheCloud(player);
			CloudSaveNetworkManager.ForceCloudSave = false;
		}
		messagemanager.UpdateMessageManager(player);
		eventrequestmanager.UpdateEventRequestManager(player, ref eventholder);
		socialrequestmanager.UpdateSocialRequestManager(player);
		if (networkpvpManager != null)
		{
			networkpvpManager.UpdateNetworkPVPManager(player);
		}
		else if (Game1.gamestate == GameState.Menu)
		{
			networkpvpManager = new NetworkPVPManager();
		}
	}

	public bool SaveToTheCloud(Player player)
	{
		if (CloudSaveNetworkManager.IsWaitingForServer_ForSomethingToDoWthCloudSave || CloudSaveNetworkManager.IsWaitingToCompleteSaveToCloud || CloudSaveNetworkManager.IsWaitingToCompleteLoadFromCloud)
		{
			return false;
		}
		cloudavemanager.SaveToCloud(player);
		return true;
	}

	public bool loadfromthecloud(Player player)
	{
		if (CloudSaveNetworkManager.IsWaitingForServer_ForSomethingToDoWthCloudSave || CloudSaveNetworkManager.IsWaitingToCompleteSaveToCloud || CloudSaveNetworkManager.IsWaitingToCompleteLoadFromCloud)
		{
			return false;
		}
		cloudavemanager.LoadFromCloud(player);
		return true;
	}
}
