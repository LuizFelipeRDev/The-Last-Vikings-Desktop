namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;

internal class BehaviorList
{
	public enum BehaviorType
	{
		RiseFromSeaWithAnimation,
		RiseFromSeaWithSlicing,
		SinkIntoSeaWithAnimation,
		SinkIntoSeaWithSlicing,
		FireFromBackGround,
		SinkInBackGround,
		MeleeChargeAtSpecificFrame,
		MeleeStartUp,
		MoveToLocation,
		MeleeFinish,
		UnderSea,
		SwimAway,
		GatherNewTargetLocation,
		None
	}
}
