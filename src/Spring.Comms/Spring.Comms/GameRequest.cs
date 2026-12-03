namespace Spring.Comms;

public class GameRequest : IReturn<DefaultResponse>
{
	public string V { get; set; }

	public string PK { get; set; }

	public string EReq { get; set; }

	public string EData { get; set; }
}
