using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
internal class SerializeEventData : DataPacket
{
	public string EvNme;

	public string Rwad;

	public string PLoad;

	public byte Pf;

	public string ww;

	public string t;
}
