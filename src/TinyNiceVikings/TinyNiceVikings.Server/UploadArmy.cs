using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class UploadArmy : DataPacket
{
	public int[] INV;

	public string NAME;

	public bool UPARMY { get; set; }

	public bool UPINV { get; set; }

	public string AD { get; set; }
}
