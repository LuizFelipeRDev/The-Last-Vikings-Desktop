namespace TinyNiceVikings.HeroInfo;

internal class HeroXPData
{
	// Desktop: manual aim is rewarded instead of punishing auto-fire.
	internal const float ManualAimXPBonus = 0.10f;

	internal static int GetXPForRaidDistance(int Distance, bool IsUsingAutoFire)
	{
		if (IsUsingAutoFire)
		{
			return Distance;
		}
		return (int)((float)Distance * (1f + ManualAimXPBonus) + 0.5f);
	}

	internal static bool HeroIsAtAssencionCap(int CurrentLevel, int CurrentAssensionLevel, out bool IsBelowTopAscension)
	{
		bool result = false;
		int nextAssensionValue = GetNextAssensionValue(CurrentLevel, CurrentAssensionLevel);
		if (CurrentLevel >= nextAssensionValue)
		{
			result = true;
		}
		if (CurrentAssensionLevel < HeroData.MaximumHeroLevel_StartsAtZero)
		{
			IsBelowTopAscension = true;
		}
		else
		{
			IsBelowTopAscension = false;
		}
		return result;
	}

	internal static int GetXPTargetForSubAssensionLevelUp(int CurrentLevel, int CurrentAssensionLevel)
	{
		int num = 100;
		return num * (CurrentLevel + 1) * (CurrentAssensionLevel + 1);
	}

	internal static int GetNextAssensionValue(int CurrentLevel, int CurrentAssensionLevel)
	{
		int result = 100;
		switch (CurrentAssensionLevel)
		{
		case 0:
			result = 9;
			break;
		case 1:
			result = 24;
			break;
		case 2:
			result = 49;
			break;
		case 3:
			result = 74;
			break;
		case 4:
			result = 99;
			break;
		}
		return result;
	}

	internal static int GetXPTarget_ForNextLevel(int SubAssencion_XPLevel, int CurrentAssensionLevel, out bool CurrentlyAtTopeLevel)
	{
		CurrentlyAtTopeLevel = HeroIsAtAssencionCap(SubAssencion_XPLevel, CurrentAssensionLevel, out var IsBelowTopAscension);
		int result = 9999999;
		if (!CurrentlyAtTopeLevel && IsBelowTopAscension)
		{
			result = GetXPTargetForSubAssensionLevelUp(CurrentAssensionLevel, SubAssencion_XPLevel);
		}
		return result;
	}

	internal static int GetEXPTarget(int GetXPTargetForThisLevel, int CurrentSubAssencion_XPLevel, int CurrentAssensionLevel, out bool IsReadyToAsscend)
	{
		int num = 100000000;
		IsReadyToAsscend = false;
		return GetXPTargetForSubAssensionLevelUp(CurrentSubAssencion_XPLevel, CurrentAssensionLevel);
	}
}
