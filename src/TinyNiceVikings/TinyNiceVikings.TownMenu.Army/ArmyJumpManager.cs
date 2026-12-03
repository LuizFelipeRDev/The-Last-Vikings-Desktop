using System.Collections.Generic;
using Microsoft.Xna.Framework;
using PixelCharacter;

namespace TinyNiceVikings.TownMenu.Army;

internal class ArmyJumpManager
{
	private List<JumpAction> jumpactions;

	public bool ArmyIsAllInBoat;

	public ArmyJumpManager(List<Character> army, Vector2 TargetLocation, int TakeOffWidth, float TakeOffXPosition, float JumpHeight, int JumpHeightTolleranceWidth, Vector2 ExtraOffsetForTargetLocation, List<Vector2> TargeLocationsAsList = null)
	{
		jumpactions = new List<JumpAction>();
		for (int i = 0; i < army.Count; i++)
		{
			if (TargeLocationsAsList == null)
			{
				JumpAction item = new JumpAction(army[i], TargetLocation + ExtraOffsetForTargetLocation, TakeOffWidth, TakeOffXPosition, JumpHeight, JumpHeightTolleranceWidth);
				jumpactions.Add(item);
			}
			else
			{
				JumpAction item2 = new JumpAction(army[i], TargeLocationsAsList[i] + ExtraOffsetForTargetLocation, TakeOffWidth, TakeOffXPosition, JumpHeight, JumpHeightTolleranceWidth);
				jumpactions.Add(item2);
			}
		}
	}

	public void UpdateArmyJumpManager(List<Character> army, float DeltaTime)
	{
		bool flag = true;
		for (int i = 0; i < jumpactions.Count; i++)
		{
			if (jumpactions[i].jumpstate == JumpState.NotJumping)
			{
				army[i].UpdateCharacter(DeltaTime);
			}
			if (jumpactions[i].jumpstate != JumpState.HasJumped)
			{
				flag = false;
			}
			jumpactions[i].UpdateJumpAction(army[i], DeltaTime);
		}
		if (flag)
		{
			ArmyIsAllInBoat = true;
		}
	}
}
