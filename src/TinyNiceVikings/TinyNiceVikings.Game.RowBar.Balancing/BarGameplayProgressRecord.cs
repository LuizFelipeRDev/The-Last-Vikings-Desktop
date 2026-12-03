using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;

namespace TinyNiceVikings.Game.RowBar.Balancing;

internal class BarGameplayProgressRecord
{
	public int ConsecutiveGoods;

	public int ConsecutivePerfects;

	public int ConsecutiveMisses;

	public int LastBigArrowDrop;

	public int TotalStrokes;

	public int TotalMissedStrokes;

	public int StrokesSinceLastMiss;

	public float CurrentScrollSpeedMultipler;

	public float MaximumSpeedMultiplier;

	public int BlockPrfectsForThisLong;

	public TargetZone LastTargetZoneHit;

	public int LastTargetZone_TargetZoneChain;

	public BarGameplayProgressRecord(BoatType boattype)
	{
		LastTargetZoneHit = TargetZone.None;
		BlockPrfectsForThisLong = 0;
		CurrentScrollSpeedMultipler = 1f;
		MaximumSpeedMultiplier = MarkerScrollSpeedData.GetMaximumScrollSpeedMultiplier(boattype);
	}

	public void DoAction(TargetZone targetzone, bool StartTheboost, bool IsLandBattleMode = false)
	{
		TotalStrokes++;
		if (targetzone == TargetZone.PerfectRow || targetzone == TargetZone.UpgradedNormalRow_NowPerfect)
		{
			ConsecutivePerfects++;
		}
		else
		{
			ConsecutivePerfects = 0;
		}
		if (targetzone != TargetZone.Miss)
		{
			ConsecutiveMisses = 0;
			StrokesSinceLastMiss++;
			CurrentScrollSpeedMultipler = 1f + (MaximumSpeedMultiplier - CurrentScrollSpeedMultipler) * 0.05f;
			BlockPrfectsForThisLong++;
		}
		else
		{
			CurrentScrollSpeedMultipler = 1f;
			TotalMissedStrokes++;
			ConsecutiveMisses++;
		}
		if (BlockPrfectsForThisLong > 0 && targetzone != TargetZone.Miss)
		{
			BlockPrfectsForThisLong--;
		}
		if (LastTargetZoneHit == TargetZone.Miss)
		{
			LastTargetZone_TargetZoneChain = 0;
			LastTargetZoneHit = targetzone;
		}
		if (LastTargetZoneHit == targetzone)
		{
			if (!TutorialForcedItems.SpecialFlagForTutorial_LandBattle_BlockChains)
			{
				LastTargetZone_TargetZoneChain++;
			}
		}
		else
		{
			LastTargetZone_TargetZoneChain = 1;
			LastTargetZoneHit = targetzone;
		}
	}
}
