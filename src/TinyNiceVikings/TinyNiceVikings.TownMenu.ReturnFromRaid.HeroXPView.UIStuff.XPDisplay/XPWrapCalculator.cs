using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.XPDisplay;

internal class XPWrapCalculator
{
	private float StartingXP;

	private float NewXPToBeAdded;

	private float TotalXPGivenToPlayer;

	private float CurrentTargetValueForThisLevel;

	private float PercentThroughLastFrame;

	private int SubAssencion_XPLevel;

	private int AsscensionLevel;

	private float StartingBarFullness;

	public float CurrentValue;

	private bool IsAtLevelCap;

	public XPWrapCalculator(Player player, int HeroIndex)
	{
		StartingXP = player.herostatusinfo.herostatuses[HeroIndex].XP;
		TotalXPGivenToPlayer = 0f;
		NewXPToBeAdded = player.livestats.CurrentDistainceForRun;
		SubAssencion_XPLevel = player.herostatusinfo.herostatuses[HeroIndex].SubAssencion_XPLevel;
		AsscensionLevel = player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel();
		CurrentTargetValueForThisLevel = HeroXPData.GetXPTarget_ForNextLevel(SubAssencion_XPLevel, AsscensionLevel, out IsAtLevelCap);
		StartingBarFullness = StartingXP / CurrentTargetValueForThisLevel;
	}

	public bool UpdateXPWrapCalculator(float PercentageThrough, Player player)
	{
		bool result = false;
		PercentageThrough = 1f - PercentageThrough;
		if (IsAtLevelCap)
		{
			CurrentValue = 1f;
		}
		else
		{
			PercentThroughLastFrame = PercentageThrough;
			if (player.stats.IsUsingAutoFire)
			{
				NewXPToBeAdded *= 0.5f;
			}
			float num = NewXPToBeAdded * PercentThroughLastFrame;
			CurrentValue = (num + StartingXP - TotalXPGivenToPlayer) / CurrentTargetValueForThisLevel;
			if (CurrentValue > 1f)
			{
				CurrentValue = 0f;
				TotalXPGivenToPlayer += CurrentTargetValueForThisLevel - StartingXP;
				StartingXP = 0f;
				result = true;
				SubAssencion_XPLevel++;
				CurrentTargetValueForThisLevel = HeroXPData.GetXPTarget_ForNextLevel(SubAssencion_XPLevel, AsscensionLevel, out IsAtLevelCap);
			}
		}
		return result;
	}
}
