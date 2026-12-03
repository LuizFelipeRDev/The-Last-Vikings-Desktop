using System;
using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetCurrentEventFromServerResponse : DataPacket
{
	public DateTime START { get; set; }

	public DateTime END { get; set; }

	public string ID { get; set; }

	public string V { get; set; }

	public string EDAT { get; set; }
}
