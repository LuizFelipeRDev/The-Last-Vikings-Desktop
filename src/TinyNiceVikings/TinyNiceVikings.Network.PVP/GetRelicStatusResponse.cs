using System.Collections.Generic;
using TinyNiceVikings.Network.PVP.RelicRequests;

namespace TinyNiceVikings.Network.PVP;

internal class GetRelicStatusResponse
{
	public List<OpponentRelicWaveData> opponentwavedata;

	public GetRelicStatusResponse(List<OpponentRelicWaveData> _opponentwavedata)
	{
		opponentwavedata = _opponentwavedata;
	}
}
