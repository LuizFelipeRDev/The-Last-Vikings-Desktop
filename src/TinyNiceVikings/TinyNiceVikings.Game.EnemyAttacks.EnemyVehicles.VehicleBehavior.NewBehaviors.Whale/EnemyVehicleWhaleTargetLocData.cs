using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors.Whale;

internal class EnemyVehicleWhaleTargetLocData
{
	public static bool HasSetUp = false;

	public static List<Vector2> WhaleTargetPositionForRise;

	public static List<Vector2> WhaleTargetPositionForMeleeStartUp;

	public static List<Vector2> WhaleTargetPositionForMeleeFinish;

	public static Vector2 WhaleTargetPosition(int ParentFrame, BehaviorList.BehaviorType currentBehaviorType)
	{
		Vector2 result = Vector2.Zero;
		switch (currentBehaviorType)
		{
		case BehaviorList.BehaviorType.RiseFromSeaWithSlicing:
			result = WhaleTargetPositionForRise[1];
			break;
		case BehaviorList.BehaviorType.MeleeStartUp:
			result = WhaleTargetPositionForMeleeStartUp[ParentFrame];
			break;
		case BehaviorList.BehaviorType.MoveToLocation:
			result = WhaleTargetPositionForMeleeStartUp[7];
			break;
		case BehaviorList.BehaviorType.MeleeFinish:
			result = WhaleTargetPositionForMeleeFinish[ParentFrame];
			break;
		case BehaviorList.BehaviorType.SinkIntoSeaWithSlicing:
			result = WhaleTargetPositionForRise[1];
			break;
		case BehaviorList.BehaviorType.UnderSea:
			result = WhaleTargetPositionForRise[1];
			break;
		case BehaviorList.BehaviorType.SwimAway:
			result = WhaleTargetPositionForRise[1];
			break;
		}
		return result;
	}

	public static void SetUpTargetPos()
	{
		HasSetUp = true;
		WhaleTargetPositionForRise = new List<Vector2>();
		WhaleTargetPositionForRise.Add(new Vector2(0f, 150f));
		WhaleTargetPositionForRise.Add(new Vector2(0f, 0f));
		WhaleTargetPositionForMeleeStartUp = new List<Vector2>();
		WhaleTargetPositionForMeleeStartUp.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeStartUp.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeStartUp.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeStartUp.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeStartUp.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeStartUp.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeStartUp.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeStartUp.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeStartUp.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeFinish = new List<Vector2>();
		WhaleTargetPositionForMeleeFinish.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeFinish.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeFinish.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeFinish.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeFinish.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeFinish.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeFinish.Add(new Vector2(-100f, -400f));
		WhaleTargetPositionForMeleeFinish.Add(new Vector2(-100f, -400f));
	}
}
