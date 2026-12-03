using Newtonsoft.Json;

namespace Spring.Comms;

internal class DataPacketClient
{
	[JsonIgnore]
	internal string EncodedData { get; set; }

	public virtual string SerializeJSON()
	{
		EncodedData = JsonConvert.SerializeObject(this);
		return EncodedData;
	}

	public virtual string DeserializeJSON(string json)
	{
		EncodedData = json;
		return "";
	}

	public DataPacket GetHandler()
	{
		DataPacket dataPacket = new DataPacket();
		dataPacket.EncodedData = EncodedData;
		return dataPacket;
	}
}
