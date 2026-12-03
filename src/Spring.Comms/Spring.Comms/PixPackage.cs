using Newtonsoft.Json;

namespace Spring.Comms;

public class PixPackage
{
	public string SID { get; set; }

	public string PT { get; set; }

	public string PPID { get; set; }

	public string PLO { get; set; }

	public string PLOH { get; set; }

	public void ConstructUserChatMsg(string inSID, string inMsg, string inCOID = "", string inPackageID = "")
	{
		SID = inSID;
		PLOH = inCOID;
		PLO = inMsg;
		PPID = inPackageID;
		PT = PIXPACKAGETYPE.USER_PACKAGE;
	}

	public void ConstructUserPackage(string inSID, object inPayLoad = null, string inPLOHeader = "0", string inPackageID = "")
	{
		SID = inSID;
		PLOH = inPLOHeader;
		if (inPayLoad == null)
		{
			PLO = "";
		}
		else
		{
			PLO = JsonConvert.SerializeObject(inPayLoad);
		}
		PPID = inPackageID;
		PT = PIXPACKAGETYPE.USER_PACKAGE;
	}

	public void ConstructPackage(string inSID, object inPayLoad = null, string inPLOHeader = "0")
	{
		SID = inSID;
		if (inPayLoad == null)
		{
			PLO = "";
		}
		else
		{
			PLO = JsonConvert.SerializeObject(inPayLoad);
		}
		PLOH = inPLOHeader;
		PPID = "";
		PT = PIXPACKAGETYPE.SERVER_PROCESS_PACKAGE;
	}
}
