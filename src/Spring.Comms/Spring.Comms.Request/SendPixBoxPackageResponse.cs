using System.Collections.Generic;
using Android.Runtime;
using Newtonsoft.Json;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class SendPixBoxPackageResponse : DataPacket
{
	public List<string> REFAIL = new List<string>();

	public string PPID { get; set; }

	[JsonProperty(PropertyName = "PLO")]
	public string PLO { get; set; }

	public string PLOH { get; set; }
}
