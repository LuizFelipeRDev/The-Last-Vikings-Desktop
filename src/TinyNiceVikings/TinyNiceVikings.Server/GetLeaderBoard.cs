using System.Collections.Generic;
using Android.Runtime;
using Spring.Comms;
using TinyNiceVikings.Network.Leaderboard;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
internal class GetLeaderBoard : DataPacket
{
	public string ID;

	public int NOENT;

	public int START;

	public LEADERBOARDTYPE LTYPE;

	public List<string> IDSTOGET;
}
