using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors.Serpent;

internal class EnemyVehicleSerpentTargetLocData
{
	public static bool HasSetUp = false;

	public static List<Vector2> SerpentTargetPositionForRise;

	public static List<Vector2> SerpentTargetPositionForMelee;

	public static List<Vector2> SerpentTargetPositionForSinkSlicing;

	public static List<Vector2> SerpentTargetPositionForSinkDeath;

	public static Vector2 SerpentTargetPosition(int ParentFrame, BehaviorList.BehaviorType currentBehaviorType)
	{
		Vector2 result = Vector2.Zero;
		switch (currentBehaviorType)
		{
		case BehaviorList.BehaviorType.RiseFromSeaWithAnimation:
			result = SerpentTargetPositionForRise[ParentFrame];
			break;
		case BehaviorList.BehaviorType.MeleeChargeAtSpecificFrame:
			result = SerpentTargetPositionForMelee[ParentFrame];
			break;
		case BehaviorList.BehaviorType.SinkIntoSeaWithAnimation:
			result = SerpentTargetPositionForSinkDeath[0];
			break;
		case BehaviorList.BehaviorType.SinkIntoSeaWithSlicing:
			result = SerpentTargetPositionForSinkSlicing[0];
			break;
		case BehaviorList.BehaviorType.FireFromBackGround:
			result = SerpentTargetPositionForSinkSlicing[0];
			break;
		case BehaviorList.BehaviorType.SinkInBackGround:
			result = SerpentTargetPositionForSinkSlicing[0];
			break;
		case BehaviorList.BehaviorType.UnderSea:
			result = SerpentTargetPositionForSinkSlicing[0];
			break;
		}
		return result;
	}

	public static void SetUpTargetPos()
	{
		HasSetUp = true;
		SerpentTargetPositionForRise = new List<Vector2>();
		SerpentTargetPositionForRise.Add(new Vector2(-200f, -50f));
		SerpentTargetPositionForRise.Add(new Vector2(-250f, -90f));
		SerpentTargetPositionForRise.Add(new Vector2(-330f, -300f));
		SerpentTargetPositionForRise.Add(new Vector2(-200f, -500f));
		SerpentTargetPositionForRise.Add(new Vector2(-110f, -500f));
		SerpentTargetPositionForRise.Add(new Vector2(-200f, -500f));
		SerpentTargetPositionForRise.Add(new Vector2(-200f, -500f));
		SerpentTargetPositionForRise.Add(new Vector2(-200f, -500f));
		SerpentTargetPositionForMelee = new List<Vector2>();
		SerpentTargetPositionForMelee.Add(new Vector2(-200f, -500f));
		SerpentTargetPositionForMelee.Add(new Vector2(-200f, -500f));
		SerpentTargetPositionForMelee.Add(new Vector2(200f, -400f));
		SerpentTargetPositionForMelee.Add(new Vector2(200f, -400f));
		SerpentTargetPositionForMelee.Add(new Vector2(-230f, -500f));
		SerpentTargetPositionForMelee.Add(new Vector2(-300f, -100f));
		SerpentTargetPositionForMelee.Add(new Vector2(-300f, -100f));
		SerpentTargetPositionForMelee.Add(new Vector2(-250f, -500f));
		SerpentTargetPositionForMelee.Add(new Vector2(-200f, -500f));
		SerpentTargetPositionForSinkSlicing = new List<Vector2>();
		SerpentTargetPositionForSinkSlicing.Add(new Vector2(0f, 0f));
		SerpentTargetPositionForSinkDeath = new List<Vector2>();
		SerpentTargetPositionForSinkDeath.Add(new Vector2(0f, 0f));
	}
}
