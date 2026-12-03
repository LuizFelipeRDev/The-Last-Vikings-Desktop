using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors.Serpent;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors.Whale;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;

internal class EnemyVehicleDrawRectData
{
	public static bool HasSetUp = false;

	public static Rectangle GatherCosmeticDrawRect(ENEMY_VEHICLE_TYPE _ParentVehicleType, int index, int ParentFrame, BehaviorList.BehaviorType currentBehaviorType, ref Vector2 DrawOrigin)
	{
		Rectangle result = Rectangle.Empty;
		switch (_ParentVehicleType)
		{
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE:
			result = WhaleCosmeticDrawInfoPerCosmetic(index, ParentFrame, currentBehaviorType, ref DrawOrigin);
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_SERPENT:
			result = SerpentCosmeticDrawInfoPerCosmetic(index, ParentFrame, currentBehaviorType, ref DrawOrigin);
			break;
		}
		return result;
	}

	public static Rectangle WhaleCosmeticDrawInfoPerCosmetic(int index, int ParentFrame, BehaviorList.BehaviorType currentBehaviorType, ref Vector2 DrawOrigin)
	{
		Rectangle result = Rectangle.Empty;
		switch (index)
		{
		case 0:
			result = WhaleAttackMouthCosmeticDrawInfoPerBehavior(ParentFrame, currentBehaviorType, ref DrawOrigin);
			break;
		case 1:
			result = WhaleAttackArmorCosmeticDrawInfoPerBehavior(ParentFrame, currentBehaviorType, ref DrawOrigin);
			break;
		case 2:
			result = WhaleAttackHarnessCosemticDrawInfoPerBehavior(ParentFrame, currentBehaviorType, ref DrawOrigin);
			break;
		}
		return result;
	}

	public static Rectangle WhaleAttackMouthCosmeticDrawInfoPerBehavior(int ParentFrame, BehaviorList.BehaviorType currentBehaviorType, ref Vector2 DrawOrigin)
	{
		Rectangle result = Rectangle.Empty;
		switch (currentBehaviorType)
		{
		case BehaviorList.BehaviorType.MeleeStartUp:
			result = WhaleData.WhaleAttackMouthRectsStart[ParentFrame];
			DrawOrigin = WhaleData.WhaleAttackMouthDrawOrgStart[ParentFrame];
			break;
		case BehaviorList.BehaviorType.MoveToLocation:
			result = WhaleData.WhaleAttackMouthRectsStart[7];
			DrawOrigin = WhaleData.WhaleAttackMouthDrawOrgStart[7];
			break;
		case BehaviorList.BehaviorType.MeleeFinish:
			result = WhaleData.WhaleAttackMouthRectsFinish[ParentFrame];
			DrawOrigin = WhaleData.WhaleAttackMouthDrawOrgFinish[ParentFrame];
			break;
		case BehaviorList.BehaviorType.SinkIntoSeaWithSlicing:
			result = WhaleData.WhaleAttackMouthRectsStart[0];
			DrawOrigin = WhaleData.WhaleAttackMouthDrawOrgStart[0];
			break;
		case BehaviorList.BehaviorType.RiseFromSeaWithSlicing:
			result = Rectangle.Empty;
			DrawOrigin = Vector2.Zero;
			break;
		case BehaviorList.BehaviorType.UnderSea:
			result = Rectangle.Empty;
			DrawOrigin = Vector2.Zero;
			break;
		case BehaviorList.BehaviorType.SwimAway:
			result = Rectangle.Empty;
			DrawOrigin = Vector2.Zero;
			break;
		}
		return result;
	}

	public static Rectangle WhaleAttackArmorCosmeticDrawInfoPerBehavior(int ParentFrame, BehaviorList.BehaviorType currentBehaviorType, ref Vector2 DrawOrigin)
	{
		Rectangle result = Rectangle.Empty;
		switch (currentBehaviorType)
		{
		case BehaviorList.BehaviorType.MeleeStartUp:
			result = WhaleData.WhaleArmorRectsStart[ParentFrame];
			DrawOrigin = WhaleData.WhaleArmorDrawOrgStart[0];
			break;
		case BehaviorList.BehaviorType.MoveToLocation:
			result = WhaleData.WhaleArmorRectsStart[7];
			DrawOrigin = WhaleData.WhaleArmorDrawOrgStart[0];
			break;
		case BehaviorList.BehaviorType.MeleeFinish:
			result = WhaleData.WhaleArmorRectsFinish[ParentFrame];
			DrawOrigin = WhaleData.WhaleArmorDrawOrgFinish[ParentFrame];
			break;
		case BehaviorList.BehaviorType.SinkIntoSeaWithSlicing:
			result = WhaleData.WhaleArmorRectsStart[0];
			DrawOrigin = WhaleData.WhaleArmorDrawOrgStart[1];
			break;
		case BehaviorList.BehaviorType.RiseFromSeaWithSlicing:
			result = WhaleData.WhaleArmorRectsStart[0];
			DrawOrigin = WhaleData.WhaleArmorDrawOrgStart[0];
			break;
		case BehaviorList.BehaviorType.UnderSea:
			result = Rectangle.Empty;
			DrawOrigin = Vector2.Zero;
			break;
		case BehaviorList.BehaviorType.SwimAway:
			result = Rectangle.Empty;
			DrawOrigin = Vector2.Zero;
			break;
		}
		return result;
	}

	public static Rectangle WhaleAttackHarnessCosemticDrawInfoPerBehavior(int ParentFrame, BehaviorList.BehaviorType currentBehaviorType, ref Vector2 DrawOrigin)
	{
		Rectangle result = Rectangle.Empty;
		switch (currentBehaviorType)
		{
		case BehaviorList.BehaviorType.MeleeStartUp:
			result = WhaleData.WhaleHarnessRectsStart[ParentFrame];
			DrawOrigin = WhaleData.WhaleHarnessDrawOrgStart[0];
			break;
		case BehaviorList.BehaviorType.MoveToLocation:
			result = WhaleData.WhaleHarnessRectsStart[7];
			DrawOrigin = WhaleData.WhaleHarnessDrawOrgStart[0];
			break;
		case BehaviorList.BehaviorType.MeleeFinish:
			result = WhaleData.WhaleHarnessRectsFinish[ParentFrame];
			DrawOrigin = WhaleData.WhaleHarnessDrawOrgFinish[ParentFrame];
			break;
		case BehaviorList.BehaviorType.SinkIntoSeaWithSlicing:
			result = WhaleData.WhaleHarnessRectsStart[0];
			DrawOrigin = WhaleData.WhaleHarnessDrawOrgStart[1];
			break;
		case BehaviorList.BehaviorType.RiseFromSeaWithSlicing:
			result = WhaleData.WhaleHarnessRectsStart[0];
			DrawOrigin = WhaleData.WhaleHarnessDrawOrgStart[0];
			break;
		case BehaviorList.BehaviorType.SwimAway:
			result = WhaleData.WhaleHarnessRectsStart[0];
			DrawOrigin = WhaleData.WhaleHarnessDrawOrgStart[0];
			break;
		case BehaviorList.BehaviorType.UnderSea:
			result = Rectangle.Empty;
			DrawOrigin = Vector2.Zero;
			break;
		}
		return result;
	}

	public static Rectangle SerpentCosmeticDrawInfoPerCosmetic(int index, int ParentFrame, BehaviorList.BehaviorType currentBehaviorType, ref Vector2 DrawOrigin)
	{
		Rectangle result = Rectangle.Empty;
		switch (index)
		{
		case 0:
			result = SerpentHeadFinCosmeticDrawInfoPerBehavior(ParentFrame, currentBehaviorType, ref DrawOrigin);
			break;
		case 1:
			result = SerpentBodyFinCosmeticDrawInfoPerBehavior(ParentFrame, currentBehaviorType, ref DrawOrigin);
			break;
		}
		return result;
	}

	public static Rectangle SerpentBodyFinCosmeticDrawInfoPerBehavior(int ParentFrame, BehaviorList.BehaviorType currentBehaviorType, ref Vector2 DrawOrigin)
	{
		Rectangle result = Rectangle.Empty;
		switch (currentBehaviorType)
		{
		case BehaviorList.BehaviorType.RiseFromSeaWithAnimation:
			result = SerpentData.SerpentRisingBodyFinRects[ParentFrame];
			DrawOrigin = SerpentData.SerpentRisingBodyFinDrawOrg[ParentFrame];
			break;
		case BehaviorList.BehaviorType.MeleeChargeAtSpecificFrame:
			result = SerpentData.SerpentAttackingBodyFinRects[ParentFrame];
			DrawOrigin = SerpentData.SerpentAttackingBodyFinDrawOrg[ParentFrame];
			break;
		case BehaviorList.BehaviorType.SinkIntoSeaWithAnimation:
			result = SerpentData.SerpentDyingBodyFinRects[ParentFrame];
			DrawOrigin = SerpentData.SerpentDyingBodyFinDrawOrg[ParentFrame];
			break;
		case BehaviorList.BehaviorType.SinkIntoSeaWithSlicing:
			result = SerpentData.SerpentSlicingBodyFinRects[0];
			DrawOrigin = SerpentData.SerpentSlicingBodyFinDrawOrg[0];
			break;
		case BehaviorList.BehaviorType.FireFromBackGround:
			result = SerpentData.SerpentDyingBodyFinRects[6];
			DrawOrigin = SerpentData.SerpentDyingBodyFinDrawOrg[6];
			break;
		case BehaviorList.BehaviorType.SinkInBackGround:
			result = SerpentData.SerpentDyingBodyFinRects[6];
			DrawOrigin = SerpentData.SerpentDyingBodyFinDrawOrg[6];
			break;
		case BehaviorList.BehaviorType.UnderSea:
			result = SerpentData.SerpentDyingBodyFinRects[6];
			DrawOrigin = SerpentData.SerpentDyingBodyFinDrawOrg[6];
			break;
		}
		return result;
	}

	public static Rectangle SerpentHeadFinCosmeticDrawInfoPerBehavior(int ParentFrame, BehaviorList.BehaviorType currentBehaviorType, ref Vector2 DrawOrigin)
	{
		Rectangle result = Rectangle.Empty;
		switch (currentBehaviorType)
		{
		case BehaviorList.BehaviorType.RiseFromSeaWithAnimation:
			result = SerpentData.SerpentRisingHeadFinRects[ParentFrame];
			DrawOrigin = SerpentData.SerpentRisingHeadFinDrawOrg[ParentFrame];
			break;
		case BehaviorList.BehaviorType.MeleeChargeAtSpecificFrame:
			result = SerpentData.SerpentAttackingHeadFinRects[ParentFrame];
			DrawOrigin = SerpentData.SerpentAttackingHeadFinDrawOrg[ParentFrame];
			break;
		case BehaviorList.BehaviorType.SinkIntoSeaWithAnimation:
			result = SerpentData.SerpentDyingHeadFinRects[ParentFrame];
			DrawOrigin = SerpentData.SerpentDyingHeadFinDrawOrg[ParentFrame];
			break;
		case BehaviorList.BehaviorType.SinkIntoSeaWithSlicing:
			result = SerpentData.SerpentSlicingHeadFinRects[0];
			DrawOrigin = SerpentData.SerpentSlicingHeadFinDrawOrg[0];
			break;
		case BehaviorList.BehaviorType.FireFromBackGround:
			result = SerpentData.SerpentDyingHeadFinRects[6];
			DrawOrigin = SerpentData.SerpentDyingHeadFinDrawOrg[6];
			break;
		case BehaviorList.BehaviorType.SinkInBackGround:
			result = SerpentData.SerpentDyingHeadFinRects[6];
			DrawOrigin = SerpentData.SerpentDyingHeadFinDrawOrg[6];
			break;
		case BehaviorList.BehaviorType.UnderSea:
			result = SerpentData.SerpentDyingHeadFinRects[7];
			DrawOrigin = SerpentData.SerpentDyingHeadFinDrawOrg[7];
			break;
		}
		return result;
	}
}
