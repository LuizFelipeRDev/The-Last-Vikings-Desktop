using System;

namespace TinyNiceVikings.Network.Events;

internal class LatestEventResponse
{
	public ServerRequestErrorType error;

	public DateTime st;

	public DateTime et;

	public int ID;

	public int V;

	public string EvNme;

	public string Rwad;

	public string PLoad;

	public byte Pf;

	public string ww;

	public string t;

	public LatestEventResponse()
	{
	}

	public LatestEventResponse(ServerRequestErrorType inError)
	{
		error = inError;
	}
}
