using Spring.Comms;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.Server;

namespace TinyNiceVikings.Network.PVP;

internal class RelicStatusManager
{
	public delegate void DEL_UploadCurrentRelicStatusResponse(UploadCurrentRelicStatusResponse eploadCurrentRelicStatusResponse, Player player);

	public delegate void Del_ServerRespondedToRelicRequest(GetRelicStatusResponse relicsepconse);

	public delegate void DEL_Relic_SmashedResponse(DestroyRelicResponse destroyrelicresonse, Player player, int Wave, int Relic, bool WasSmashedInRaceMode, string UID_ToSendMessageTo);

	public void SendMyStatusToTheServer(Player player)
	{
		RelicStatusPack relicStatusPack = new RelicStatusPack();
		relicStatusPack.SetRelicStatusPackFromLocalPlayer(player);
		UploadCurrentRelicStatusRequest inRequest = new UploadCurrentRelicStatusRequest(relicStatusPack);
		DoUpdateRelics doUpdateRelics = new DoUpdateRelics(inRequest, ServerRespondedToRelicStatusSubmit, player);
	}

	public void EGG_I_AMACLIENTSENDING_MY_RELIC_STATUS_TO_THE_SERVER(UploadCurrentRelicStatusRequest uploadmystatusrequest, DEL_UploadCurrentRelicStatusResponse outdelegate)
	{
	}

	public void ServerRespondedToRelicStatusSubmit(UploadCurrentRelicStatusResponse eploadCurrentRelicStatusResponse, Player player)
	{
	}

	public void GetRelicStatusFromOtherPlayer(string UIDOfOtherPlayer)
	{
		GetRelicStatusRequest inRequest = new GetRelicStatusRequest(UIDOfOtherPlayer, SocialType.Vikings_UID);
		DoGetOpponentRelics doGetOpponentRelics = new DoGetOpponentRelics(inRequest, ServerRespondedToRelicRequest);
	}

	public void EGG_IAMASKING_FOR_ANOTHER_PLAYERS_RELICS(GetRelicStatusRequest getRelicStatusRequest, Del_ServerRespondedToRelicRequest outdelegate)
	{
	}

	public void ServerRespondedToRelicRequest(GetRelicStatusResponse relicsepconse)
	{
	}

	public void DestroyOtherPlayersRelic(int Wave, byte Relic, string UIDTOSmash, Player player, bool WasSmashedInRaceMode, SocialType socialtype)
	{
		bool HasThisID;
		string thisUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
		DestroyRelicRequest inRequest = new DestroyRelicRequest(Wave, Relic, thisUID, UIDTOSmash);
		DoSmashRelics doSmashRelics = new DoSmashRelics(inRequest, Relic_SmashedResponse, player, WasSmashedInRaceMode);
	}

	public void EGGONE_SMASHOTHERPLAYERSRELIC(DestroyRelicRequest relicdestroyrequest, DEL_Relic_SmashedResponse outdelegate, Player player, bool WasSmashedInRaceMode)
	{
		int waveToTakeRelicFrom = relicdestroyrequest.WaveToTakeRelicFrom;
		int relicToDestroy = relicdestroyrequest.RelicToDestroy;
		string uID_OFPersonWhoseRelicI_Will_Smash = relicdestroyrequest.UID_OFPersonWhoseRelicI_Will_Smash;
		DestroyRelicResponse destroyrelicresonse = new DestroyRelicResponse();
		outdelegate(destroyrelicresonse, player, waveToTakeRelicFrom, relicToDestroy, WasSmashedInRaceMode, uID_OFPersonWhoseRelicI_Will_Smash);
	}

	public void Relic_SmashedResponse(DestroyRelicResponse destroyrelicresonse, Player player, int Wave, int Relic, bool WasSmashedInRaceMode, string UID_ToSendMessageTo)
	{
		Message_LostRelic message_LostRelic = new Message_LostRelic();
		bool HasThisID;
		string thisUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
		message_LostRelic.UIDOfAttacker = thisUID;
		message_LostRelic.DisplayNameOfAttacker = player.socialData.GetMainDisplayName();
		message_LostRelic.RelicWaveTakenFrom = Wave;
		message_LostRelic.RelicIndexTaken = (byte)Relic;
		message_LostRelic.WasLostFromRace = WasSmashedInRaceMode;
		player.playermessagemanager.AddNewMessageToSend(message_LostRelic, UID_ToSendMessageTo, SocialType.Vikings_UID);
		Gpgs_Battle.PVPRace_BeatAnotherPlayer();
	}
}
