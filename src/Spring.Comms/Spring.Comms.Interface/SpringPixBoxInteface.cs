namespace Spring.Comms.Interface;

public interface SpringPixBoxInteface
{
	bool MsgRecieved(PixPackage inPixMsg);

	bool MsgSent(string inMID, string inCOID);

	bool RequestRecieved(PixPackage inPixMsg);

	bool RequestFullfiled(PixPackage inPixMsg);

	void MsgSentFailed();
}
