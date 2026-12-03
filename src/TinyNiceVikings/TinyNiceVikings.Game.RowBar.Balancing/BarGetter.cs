using System;
using System.Collections.Generic;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.RowBar.Balancing.LandBattle;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.RowBar.Balancing;

internal class BarGetter
{
	private static float LandBattle_ExtraAttackWidth;

	private static float LandBattle_ExtraCriticalWidth;

	private static float LandBattle_ExtraEvadeWidth;

	private static float LandBattle_ExtraBarSpeedWidth;

	private static float LandBattle_ReplenishATroopWidth;

	private static float LandBattle_SpecialWidth;

	internal static List<BarZoneDataEntry> GetNextBarData(BoatType boattype, BarGameplayProgressRecord progressrecord, Player player)
	{
		float num = 0f;
		float num2 = 0f;
		List<TargetZone> targetzones = new List<TargetZone>();
		List<BarZoneDataEntry> list = new List<BarZoneDataEntry>();
		TargetZone item = TargetZone.NormalRow;
		float FullLengthOfZones = 0f;
		float num3 = 0f;
		float ArrowWidth = 0f;
		float PerfectWidth = 0f;
		float PerfectWidth2 = 0f;
		float SpecialWidth = 0f;
		TargetZone targetzone = TargetZone.None;
		LandBattle_ExtraAttackWidth = 0f;
		LandBattle_ExtraCriticalWidth = 0f;
		LandBattle_ExtraEvadeWidth = 0f;
		LandBattle_ExtraBarSpeedWidth = 0f;
		LandBattle_ReplenishATroopWidth = 0f;
		LandBattle_SpecialWidth = 0f;
		if (Game1.IsPlayingLandBattle && RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame)
		{
			SetLandbattleZones(ref targetzones, ref FullLengthOfZones, progressrecord);
		}
		else
		{
			num3 = Balancing_NormalTargetZone.GetWidthForNormalTargtZone(boattype, progressrecord);
			if (HeroActiveSpecialsData.PercentageBoostsAreUpgraded > 0f && progressrecord.ConsecutivePerfects <= 3 && (float)Game1.Rnd.Next(0, 100) < HeroActiveSpecialsData.PercentageBoostsAreUpgraded)
			{
				item = TargetZone.UpgradedNormalRow_NowPerfect;
				num = num3;
				num3 = 0f;
			}
			targetzones.Add(item);
			FullLengthOfZones = num3 + num;
			PerfectWidth2 = 0f;
			if (Balancing_PerfectTargetZone.WillThisHavePerfect(ref PerfectWidth2, boattype, progressrecord))
			{
				targetzones.Add(TargetZone.PerfectRow);
				FullLengthOfZones += PerfectWidth2;
			}
			PerfectWidth = 0f;
			if (Balancing_EasyTargetZone.WillThisHaveAnEasy(ref PerfectWidth, boattype, progressrecord))
			{
				item = TargetZone.EasyRow;
				if (HeroActiveSpecialsData.PercentageBoostsAreUpgraded > 0f && (float)Game1.Rnd.Next(0, 100) < HeroActiveSpecialsData.PercentageBoostsAreUpgraded)
				{
					item = TargetZone.UpgradedEasyRow_NowMedium;
					num2 = PerfectWidth;
					PerfectWidth = 0f;
				}
				targetzones.Add(item);
				FullLengthOfZones += PerfectWidth + num2;
			}
			ArrowWidth = 0f;
			if (player.stats.TotalRaidsAttempted > 0 && Balancing_ArrowsTargetZone.WillThisHaveArrows(ref ArrowWidth, boattype, progressrecord))
			{
				targetzones.Add(TargetZone.Arrows);
				FullLengthOfZones += ArrowWidth;
			}
			SpecialWidth = 0f;
			if (Balancing_HeroSpecialsZone.WillThisBarHaveAHeroSpecial(ref SpecialWidth, boattype, progressrecord, out targetzone))
			{
				targetzones.Add(TargetZone.HeroSpecialUnnasigned);
				FullLengthOfZones += SpecialWidth;
			}
		}
		bool flag = false;
		int num4 = targetzones.Count;
		float lastEnd = 0f;
		while (!flag)
		{
			int index = Game1.Rnd.Next(0, targetzones.Count);
			item = targetzones[index];
			BarZoneDataEntry barZoneDataEntry = new BarZoneDataEntry();
			switch (item)
			{
			case TargetZone.Arrows:
				barZoneDataEntry.StartPoint = getStartPoint(lastEnd, FullLengthOfZones, num4);
				barZoneDataEntry.EndPoint = barZoneDataEntry.StartPoint + ArrowWidth;
				FullLengthOfZones -= ArrowWidth;
				barZoneDataEntry.targetzonetype = TargetZone.Arrows;
				break;
			case TargetZone.EasyRow:
				barZoneDataEntry.StartPoint = getStartPoint(lastEnd, FullLengthOfZones, num4);
				barZoneDataEntry.EndPoint = barZoneDataEntry.StartPoint + PerfectWidth;
				FullLengthOfZones -= PerfectWidth;
				barZoneDataEntry.targetzonetype = TargetZone.EasyRow;
				break;
			case TargetZone.NormalRow:
				barZoneDataEntry.StartPoint = getStartPoint(lastEnd, FullLengthOfZones, num4);
				barZoneDataEntry.EndPoint = barZoneDataEntry.StartPoint + num3;
				FullLengthOfZones -= num3;
				barZoneDataEntry.targetzonetype = TargetZone.NormalRow;
				break;
			case TargetZone.PerfectRow:
				barZoneDataEntry.StartPoint = getStartPoint(lastEnd, FullLengthOfZones, num4);
				barZoneDataEntry.EndPoint = barZoneDataEntry.StartPoint + PerfectWidth2;
				barZoneDataEntry.targetzonetype = TargetZone.PerfectRow;
				FullLengthOfZones -= PerfectWidth2;
				break;
			case TargetZone.UpgradedEasyRow_NowMedium:
				barZoneDataEntry.StartPoint = getStartPoint(lastEnd, FullLengthOfZones, num4);
				barZoneDataEntry.EndPoint = barZoneDataEntry.StartPoint + num2;
				barZoneDataEntry.targetzonetype = TargetZone.UpgradedEasyRow_NowMedium;
				FullLengthOfZones -= num2;
				break;
			case TargetZone.UpgradedNormalRow_NowPerfect:
				barZoneDataEntry.StartPoint = getStartPoint(lastEnd, FullLengthOfZones, num4);
				barZoneDataEntry.EndPoint = barZoneDataEntry.StartPoint + num;
				barZoneDataEntry.targetzonetype = TargetZone.UpgradedNormalRow_NowPerfect;
				FullLengthOfZones -= num;
				break;
			case TargetZone.HeroSpecialUnnasigned:
				barZoneDataEntry.StartPoint = getStartPoint(lastEnd, FullLengthOfZones, num4);
				barZoneDataEntry.EndPoint = barZoneDataEntry.StartPoint + SpecialWidth;
				barZoneDataEntry.targetzonetype = targetzone;
				FullLengthOfZones -= SpecialWidth;
				break;
			case TargetZone.LandBattle_ExtraAttack:
				barZoneDataEntry.StartPoint = getStartPoint(lastEnd, FullLengthOfZones, num4);
				barZoneDataEntry.EndPoint = barZoneDataEntry.StartPoint + LandBattle_ExtraAttackWidth;
				barZoneDataEntry.targetzonetype = item;
				FullLengthOfZones -= LandBattle_ExtraAttackWidth;
				break;
			case TargetZone.LandBattle_ExtraEvade:
				barZoneDataEntry.StartPoint = getStartPoint(lastEnd, FullLengthOfZones, num4);
				barZoneDataEntry.EndPoint = barZoneDataEntry.StartPoint + LandBattle_ExtraEvadeWidth;
				barZoneDataEntry.targetzonetype = item;
				FullLengthOfZones -= LandBattle_ExtraEvadeWidth;
				break;
			case TargetZone.LandBattle_ExtraCritical:
				barZoneDataEntry.StartPoint = getStartPoint(lastEnd, FullLengthOfZones, num4);
				barZoneDataEntry.EndPoint = barZoneDataEntry.StartPoint + LandBattle_ExtraCriticalWidth;
				barZoneDataEntry.targetzonetype = item;
				FullLengthOfZones -= LandBattle_ExtraCriticalWidth;
				break;
			case TargetZone.LandBattle_ExtraBarSpeed:
				barZoneDataEntry.StartPoint = getStartPoint(lastEnd, FullLengthOfZones, num4);
				barZoneDataEntry.EndPoint = barZoneDataEntry.StartPoint + LandBattle_ExtraBarSpeedWidth;
				barZoneDataEntry.targetzonetype = item;
				FullLengthOfZones -= LandBattle_ExtraBarSpeedWidth;
				break;
			case TargetZone.LandBattle_ReplenishATroop:
				barZoneDataEntry.StartPoint = getStartPoint(lastEnd, FullLengthOfZones, num4);
				barZoneDataEntry.EndPoint = barZoneDataEntry.StartPoint + LandBattle_ReplenishATroopWidth;
				barZoneDataEntry.targetzonetype = item;
				FullLengthOfZones -= LandBattle_ReplenishATroopWidth;
				break;
			}
			num4--;
			targetzones.RemoveAt(index);
			lastEnd = barZoneDataEntry.EndPoint;
			list.Add(barZoneDataEntry);
			if (targetzones.Count == 0)
			{
				flag = true;
			}
		}
		return list;
	}

	private static float getStartPoint(float LastEnd, float FullLengthOfZones, int TotalNumberOfZones)
	{
		return Game1.Rnd.Next((int)LastEnd, (int)Math.Max(LastEnd + 1f, (int)((RowBarData.FullBarLength - FullLengthOfZones) / (float)TotalNumberOfZones)));
	}

	private static void SetLandbattleZones(ref List<TargetZone> targetzones, ref float FullLengthOfZones, BarGameplayProgressRecord progressrecord)
	{
		LandBattle_ExtraAttackWidth = Balancing_Zone.GetWidthForAttackZone(progressrecord);
		if (LandBattle_ExtraAttackWidth > 0f)
		{
			targetzones.Add(TargetZone.LandBattle_ExtraAttack);
		}
		LandBattle_ExtraCriticalWidth = Balancing_Zone.GetWidthForCriticalZone(progressrecord);
		if (LandBattle_ExtraCriticalWidth > 0f)
		{
			targetzones.Add(TargetZone.LandBattle_ExtraCritical);
		}
		LandBattle_ExtraEvadeWidth = Balancing_Zone.GetWidthForEvadeZone(progressrecord);
		if (LandBattle_ExtraEvadeWidth > 0f)
		{
			targetzones.Add(TargetZone.LandBattle_ExtraEvade);
		}
		LandBattle_ExtraBarSpeedWidth = Balancing_Zone.GetWidthForSpeedUp(progressrecord);
		if (LandBattle_ExtraEvadeWidth > 0f)
		{
			targetzones.Add(TargetZone.LandBattle_ExtraBarSpeed);
		}
		LandBattle_ReplenishATroopWidth = Balancing_Zone.GetWidthForReplenishATroop(progressrecord);
		if (LandBattle_ReplenishATroopWidth > 0f)
		{
			targetzones.Add(TargetZone.LandBattle_ReplenishATroop);
		}
		FullLengthOfZones += LandBattle_ExtraAttackWidth + LandBattle_ExtraCriticalWidth + LandBattle_ExtraEvadeWidth + LandBattle_ExtraBarSpeedWidth + LandBattle_ReplenishATroopWidth + LandBattle_SpecialWidth;
	}
}
