namespace TinyNiceVikings.Network.CloudSave;

internal class SaveToCloudRequest
{
	public string Player_UID;

	public string CoudSaveDataString;

	public SaveToCloudRequest(string _Player_UID, string _CloudSaveData)
	{
		Player_UID = _Player_UID;
		CoudSaveDataString = _CloudSaveData;
	}
}
