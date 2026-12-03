namespace TinyNiceVikings.Network.PVP;

internal class UploadCurrentRelicStatusRequest
{
	public RelicStatusPack relicstatuspack;

	public UploadCurrentRelicStatusRequest(RelicStatusPack _relicstatuspack)
	{
		relicstatuspack = _relicstatuspack;
	}
}
