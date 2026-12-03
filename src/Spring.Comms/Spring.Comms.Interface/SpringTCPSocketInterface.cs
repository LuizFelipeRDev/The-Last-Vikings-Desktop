using Spring.Comms.Request;

namespace Spring.Comms.Interface;

public interface SpringTCPSocketInterface
{
	void Disconnected();

	void Connected();

	void FailedConnection();

	void LoginSucceded(LoginResponse inResponse);

	void LoginFailed(ErrorDataPacket inErrorDataPacket);

	void SessionConnected();

	void SessionDisconnected();
}
