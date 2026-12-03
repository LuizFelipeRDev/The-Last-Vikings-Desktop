namespace TinyNiceVikings.WorldLayout.BackgroundData;

internal class BackgroundDataHandler
{
	private float NextDistanceTheshold;

	private int CurrentIndex;

	private BackgroundTypePair[] BGData;

	public bool WorldIsComplete;

	public void InitializeBackgroundDataHandler(BackgroundTypePair[] _BGData)
	{
		WorldIsComplete = false;
		CurrentIndex = 0;
		BGData = _BGData;
		NextDistanceTheshold = 0f;
	}

	public int UpdateBackgroundDataHandler(float XPos)
	{
		int result = -1;
		if (XPos >= NextDistanceTheshold && !WorldIsComplete)
		{
			if (CurrentIndex >= BGData.Length)
			{
				WorldIsComplete = true;
			}
			else
			{
				result = BGData[CurrentIndex].TypeOfEnvironmentAsInt;
				NextDistanceTheshold = BGData[CurrentIndex].StopingXpositionInWorld;
				CurrentIndex++;
			}
		}
		return result;
	}
}
