using System.Collections.Generic;
using Android.Runtime;

namespace Spring.Comms;

[Preserve(AllMembers = true)]
public class ErrorDataPacket : DataPacket
{
	public List<string> MsgHeadStacks;

	public List<string> MsgBodyStacks;

	public byte ErrorPayload;

	public static bool IsErrorDataPacket(string inJSONString)
	{
		if (inJSONString.Contains("MsgHeadStacks") && inJSONString.Contains("ErrorPayload"))
		{
			return true;
		}
		return false;
	}

	public ErrorDataPacket()
	{
		MsgHeadStacks = new List<string>();
		MsgBodyStacks = new List<string>();
	}
}
