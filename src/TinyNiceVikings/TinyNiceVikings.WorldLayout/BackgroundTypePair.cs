namespace TinyNiceVikings.WorldLayout;

internal class BackgroundTypePair
{
	public float StopingXpositionInWorld;

	public int TypeOfEnvironmentAsInt;

	public BackgroundTypePair(int Type, float XLocationToStop)
	{
		TypeOfEnvironmentAsInt = Type;
		StopingXpositionInWorld = XLocationToStop;
	}
}
