namespace TinyNiceVikings.Network.PVP;

internal class DestroyRelicRequest
{
	public int WaveToTakeRelicFrom;

	public byte RelicToDestroy;

	public string UIDOfMe_ThePersonDoingTheSmashing;

	public string UID_OFPersonWhoseRelicI_Will_Smash;

	public DestroyRelicRequest(int _WaveToTakeRelicFrom, byte _RelicToDestroy, string _UIDOfMe_ThePersonDoingTheSmashing, string _UID_OFPersonWhoseRelicI_Will_Smash)
	{
		WaveToTakeRelicFrom = _WaveToTakeRelicFrom;
		RelicToDestroy = _RelicToDestroy;
		UID_OFPersonWhoseRelicI_Will_Smash = _UID_OFPersonWhoseRelicI_Will_Smash;
		UIDOfMe_ThePersonDoingTheSmashing = _UIDOfMe_ThePersonDoingTheSmashing;
	}
}
