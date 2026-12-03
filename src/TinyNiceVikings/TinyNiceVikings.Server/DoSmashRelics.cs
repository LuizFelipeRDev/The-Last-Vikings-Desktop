using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.PVP;

namespace TinyNiceVikings.Server;

internal class DoSmashRelics
{
	private Player Player;

	private GetInbox RequestData;

	private RelicStatusManager.DEL_Relic_SmashedResponse delegateCallback;

	private bool WasSmashedInRaceMode;

	private int Wave;

	private int Relic;

	private string UIDOfOpponent;

	public DoSmashRelics(DestroyRelicRequest inRequest, RelicStatusManager.DEL_Relic_SmashedResponse inDelegate, Player _player, bool inWasSmashedInRaceMode)
	{
		WasSmashedInRaceMode = inWasSmashedInRaceMode;
		Player = _player;
		delegateCallback = inDelegate;
		Wave = inRequest.WaveToTakeRelicFrom;
		Relic = inRequest.RelicToDestroy;
		UIDOfOpponent = inRequest.UID_OFPersonWhoseRelicI_Will_Smash;
		DoRequest(inRequest);
	}

	public void DoRequest(DestroyRelicRequest inRequest)
	{
		bool HasThisID;
		string thisUID = Player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
		if (!HasThisID)
		{
			DestroyRelicResponse destroyrelicresonse = new DestroyRelicResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			delegateCallback(destroyrelicresonse, Player, Wave, Relic, WasSmashedInRaceMode, UIDOfOpponent);
		}
		GetInbox inReq = (RequestData = new GetInbox
		{
			PID = thisUID
		});
		if (!SpringCommManager.Singleton.DoRequest<GetInboxResponse>(inReq, CallToDelegate))
		{
			DestroyRelicResponse destroyrelicresonse2 = new DestroyRelicResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			delegateCallback(destroyrelicresonse2, Player, Wave, Relic, WasSmashedInRaceMode, UIDOfOpponent);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetInboxResponse))
		{
			ErrorDataPacket errorDataPacket = inResponse as ErrorDataPacket;
			DestroyRelicResponse destroyRelicResponse = new DestroyRelicResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			if (errorDataPacket != null && errorDataPacket.MsgHeadStacks[0] == "SMASHED_ALREADY")
			{
				destroyRelicResponse.errortype = ServerRequestErrorType.RelicWasNotSmashed_SomeoneElseJustSMashedIt_TryAgain;
			}
			delegateCallback(destroyRelicResponse, Player, Wave, Relic, WasSmashedInRaceMode, UIDOfOpponent);
		}
		else
		{
			DestroyRelicResponse destroyrelicresonse = new DestroyRelicResponse
			{
				errortype = ServerRequestErrorType.NoError_EverythingIsGreat
			};
			delegateCallback(destroyrelicresonse, Player, Wave, Relic, WasSmashedInRaceMode, UIDOfOpponent);
		}
	}
}
