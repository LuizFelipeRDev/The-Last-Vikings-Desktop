using System.Collections.Generic;
using Android.Runtime;
using Spring.Comms;
using TinyNiceVikings.Network.Leaderboard;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
internal class GetEventBoard : DataPacket
{
	public string EID;

	public int NOENT;

	public int START;

	public LEADERBOARDTYPE LTYPE;

	public List<string> IDSTOGET;
}
