using Android.Runtime;
using Newtonsoft.Json;

namespace Spring.Comms;

[Preserve(AllMembers = true)]
public class DataPacket
{
	[JsonIgnore]
	private string encodedData = "";

	[JsonIgnore]
	private string publicKey = "";

	[JsonIgnore]
	internal string EncodedData
	{
		get
		{
			return encodedData;
		}
		set
		{
			encodedData = value;
		}
	}

	[JsonIgnore]
	internal string PublicKey
	{
		get
		{
			return publicKey;
		}
		set
		{
			publicKey = value;
		}
	}

	public virtual string SerializeJSON()
	{
		EncodedData = JsonConvert.SerializeObject(this);
		return EncodedData;
	}

	public virtual string DeepSerializeJSON()
	{
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
		jsonSerializerSettings.TypeNameHandling = TypeNameHandling.Auto;
		EncodedData = JsonConvert.SerializeObject(this, Formatting.None, jsonSerializerSettings);
		return EncodedData;
	}

	public virtual string DeserializeJSON(string json)
	{
		EncodedData = json;
		return "";
	}
}
