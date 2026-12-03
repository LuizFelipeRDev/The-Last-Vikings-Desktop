using System.Collections.Generic;

namespace TinyNiceVikings.Network.EventLeaderboardsParty;

internal class EventLeaderboardEntry
{
	public List<EventMemberStatus> PartyMembers;

	public int CurrentGlobalRankingForThisParty;
}
