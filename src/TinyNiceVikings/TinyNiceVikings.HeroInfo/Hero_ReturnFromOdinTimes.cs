namespace TinyNiceVikings.HeroInfo;

internal class Hero_ReturnFromOdinTimes
{
	internal static int getNumberOfHoursBeforeReturn(int HeroIndex, int HeroLevel)
	{
		int result = (HeroLevel + 1) * 2;
		if (HeroLevel == 0)
		{
			result = 2;
		}
		if (HeroLevel == 1)
		{
			result = 6;
		}
		if (HeroLevel > 2)
		{
			result = 12;
		}
		if (HeroLevel > 3)
		{
			result = 24;
		}
		if (HeroLevel > 4)
		{
			result = 48;
		}
		return result;
	}
}
