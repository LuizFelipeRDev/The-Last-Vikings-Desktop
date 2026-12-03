using System.Collections.Generic;

namespace TinyNiceVikings.Network.PVP.RelicRequests;

internal class OpponentRelicWaveData
{
	public List<InidvidualRelicStatus> opponentindividualrelicstatus;

	public OpponentRelicWaveData(List<InidvidualRelicStatus> _opponentindividualrelicstatus)
	{
		opponentindividualrelicstatus = _opponentindividualrelicstatus;
	}
}
