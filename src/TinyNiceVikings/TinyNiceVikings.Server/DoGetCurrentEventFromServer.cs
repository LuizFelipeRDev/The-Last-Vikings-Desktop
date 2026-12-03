using System;
using Newtonsoft.Json;
using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Events;

namespace TinyNiceVikings.Server;

internal class DoGetCurrentEventFromServer
{
	private EventRequestManager.DEL_EventDataResponseRetrieved delegateCallback;

	private GetCurrentEventFromServer DataPacket;

	public DoGetCurrentEventFromServer(GetCurrentEventFromServer inRequest, EventRequestManager.DEL_EventDataResponseRetrieved inDelegate)
	{
		delegateCallback = inDelegate;
		DoRequest(inRequest);
	}

	public void DoRequest(GetCurrentEventFromServer inRequest)
	{
		DataPacket = new GetCurrentEventFromServer
		{
			VERSION = ""
		};
		if (!SpringCommManager.Singleton.DoRequest<GetCurrentEventFromServerResponse>(DataPacket, CallToDelegate))
		{
			LatestEventResponse response = new LatestEventResponse(ServerRequestErrorType.NoInternet);
			delegateCallback(response);
		}
	}

	private bool SerializePayload(GetCurrentEventFromServerResponse inServerResponse, ref LatestEventResponse inLESponese)
	{
		try
		{
			SerializeEventData serializeEventData = JsonConvert.DeserializeObject<SerializeEventData>(inServerResponse.EDAT);
			if (serializeEventData == null)
			{
				return false;
			}
			inLESponese.ID = int.Parse(inServerResponse.ID);
			inLESponese.V = int.Parse(inServerResponse.V);
			inLESponese.st = inServerResponse.START;
			inLESponese.et = inServerResponse.END;
			inLESponese.EvNme = serializeEventData.EvNme;
			inLESponese.Rwad = serializeEventData.Rwad;
			inLESponese.PLoad = serializeEventData.PLoad;
			inLESponese.Pf = serializeEventData.Pf;
			inLESponese.ww = serializeEventData.ww;
			inLESponese.t = serializeEventData.t;
		}
		catch
		{
			return false;
		}
		return true;
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetCurrentEventFromServerResponse inServerResponse))
		{
			ErrorDataPacket errorDataPacket = inResponse as ErrorDataPacket;
			LatestEventResponse latestEventResponse = new LatestEventResponse(ServerRequestErrorType.NoInternet);
			if (errorDataPacket != null)
			{
				if (errorDataPacket.MsgHeadStacks[0] == "EVENT IS NOT RUNNING")
				{
					Console.WriteLine("EVENT NOT RUNNING");
					latestEventResponse.error = ServerRequestErrorType.NoEventWasFound;
				}
				if (errorDataPacket.MsgHeadStacks[0] == "NO EVENT TO GET!!")
				{
					Console.WriteLine("NO EVENT");
					latestEventResponse.error = ServerRequestErrorType.NoInternet;
				}
			}
			delegateCallback(latestEventResponse);
		}
		else
		{
			LatestEventResponse inLESponese = new LatestEventResponse(ServerRequestErrorType.NoError_EverythingIsGreat);
			if (!SerializePayload(inServerResponse, ref inLESponese))
			{
				ErrorDataPacket errorDataPacket2 = inResponse as ErrorDataPacket;
				LatestEventResponse latestEventResponse2 = new LatestEventResponse(ServerRequestErrorType.NoInternet);
				delegateCallback(inLESponese);
			}
			else
			{
				delegateCallback(inLESponese);
			}
		}
	}
}
