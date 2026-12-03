using System;
using TinyNiceVikings.LandBattles;

namespace TinyNiceVikings.Game.RowBar.Balancing.LandBattle;

internal class Balancing_Zone
{
	internal static float GetWidthForAttackZone(BarGameplayProgressRecord progressrecord)
	{
		float Width = RowBarData.FullBarLength * RowBarData.Land_BaseValue_DamageMultiplier;
		if (progressrecord.ConsecutiveMisses > 1)
		{
			Width += RowBarData.FullBarLength * RowBarData.Land_BaseValue_DamageMultiplier * Math.Min(1f, ((float)progressrecord.ConsecutiveMisses - 1f) * 0.1f);
		}
		CalWidthLandBattle(ref Width, progressrecord.LastTargetZone_TargetZoneChain, TargetZone.LandBattle_ExtraAttack, progressrecord.LastTargetZoneHit);
		return Width;
	}

	internal static void CalWidthLandBattle(ref float Width, int ChainLength, TargetZone thistype, TargetZone HistoryType)
	{
		if (FlagSettings.BlockNewLandBattleModifierBubbles || thistype != HistoryType)
		{
			return;
		}
		if (ChainLength == 1)
		{
			Width *= 0.666f;
		}
		else if (ChainLength >= 2)
		{
			Width *= 0.45f;
			for (int i = 0; i < ChainLength - 2; i++)
			{
				Width *= 0.8f;
			}
			if (Width < 3f)
			{
				Width = 4f;
			}
		}
	}

	internal static float GetWidthForCriticalZone(BarGameplayProgressRecord progressrecord)
	{
		float Width = RowBarData.FullBarLength * RowBarData.Land_BaseValue_CritMultiplier;
		if (progressrecord.ConsecutiveMisses > 1)
		{
			Width += RowBarData.FullBarLength * RowBarData.Land_BaseValue_CritMultiplier * Math.Min(1f, ((float)progressrecord.ConsecutiveMisses - 1f) * 0.1f);
		}
		if (!TargetZoneManager.LandBattle_ExtraCritical_Enabled)
		{
			Width = 0f;
		}
		CalWidthLandBattle(ref Width, progressrecord.LastTargetZone_TargetZoneChain, TargetZone.LandBattle_ExtraCritical, progressrecord.LastTargetZoneHit);
		return Width;
	}

	internal static float GetWidthForEvadeZone(BarGameplayProgressRecord progressrecord)
	{
		float Width = RowBarData.FullBarLength * RowBarData.Land_BaseValue_EvadeMultiplier;
		if (progressrecord.ConsecutiveMisses > 1)
		{
			Width += RowBarData.FullBarLength * RowBarData.Land_BaseValue_EvadeMultiplier * Math.Min(1f, ((float)progressrecord.ConsecutiveMisses - 1f) * 0.1f);
		}
		if (!TargetZoneManager.LandBattle_ExtraEvade_Enabled)
		{
			Width = 0f;
		}
		CalWidthLandBattle(ref Width, progressrecord.LastTargetZone_TargetZoneChain, TargetZone.LandBattle_ExtraEvade, progressrecord.LastTargetZoneHit);
		return Width;
	}

	internal static float GetWidthForSpeedUp(BarGameplayProgressRecord progressrecord)
	{
		float Width = RowBarData.FullBarLength * RowBarData.Land_BaseValue_SpeedUpMult;
		if (progressrecord.ConsecutiveMisses > 1)
		{
			Width += RowBarData.FullBarLength * RowBarData.Land_BaseValue_SpeedUpMult * Math.Min(1f, ((float)progressrecord.ConsecutiveMisses - 1f) * 0.1f);
		}
		if (!TargetZoneManager.LandBattle_ExtraBarSpeed_Enabled)
		{
			Width = 0f;
		}
		CalWidthLandBattle(ref Width, progressrecord.LastTargetZone_TargetZoneChain, TargetZone.LandBattle_ExtraBarSpeed, progressrecord.LastTargetZoneHit);
		return Width;
	}

	internal static float GetWidthForReplenishATroop(BarGameplayProgressRecord progressrecord)
	{
		float num = RowBarData.FullBarLength * RowBarData.Land_BaseValue_Replenish;
		if (progressrecord.ConsecutiveMisses > 1)
		{
			num += RowBarData.FullBarLength * RowBarData.Land_BaseValue_Replenish * Math.Min(1f, ((float)progressrecord.ConsecutiveMisses - 1f) * 0.1f);
		}
		if (!TargetZoneManager.LandBattle_ReplenishATroop_Enabled)
		{
			num = 0f;
		}
		return num;
	}
}
