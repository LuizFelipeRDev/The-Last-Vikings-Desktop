using System;
using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class Session : DataPacket
{
	public string SCOMMKEY { get; set; }

	public string GenerateSessionUID()
	{
		return Guid.NewGuid().ToString();
	}
}
