using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.DiceRoller;

internal class RollingDice : GameObject
{
	private List<DiceObject> DiceHistory;

	private float RollTimer;

	private bool HasStoppedRoll;

	private int LastFrameValue;

	public RollingDice()
	{
		vLocation = new Vector2(712f, 450f);
		scale = 5f;
		DiceHistory = new List<DiceObject>();
		for (int i = 0; i < 20; i++)
		{
			DiceObject item = new DiceObject
			{
				scale = scale,
				bActive = false
			};
			DiceHistory.Add(item);
		}
		DiceHistory[0].Activate(0, IsPermanent: false);
		HasStoppedRoll = false;
	}

	public void SetRoll(int Index)
	{
		HasStoppedRoll = true;
		for (int i = 0; i < DiceHistory.Count - 1; i++)
		{
			DiceHistory[i].bActive = false;
		}
		DiceHistory[DiceHistory.Count - 1].Activate(Index, IsPermanent: true);
	}

	public int UpdateRollingDice(float DeltaTime, out bool PlayerStoppedRoll, Player player, bool CanStopDice)
	{
		PlayerStoppedRoll = false;
		if (!HasStoppedRoll)
		{
			for (int i = 0; i < DiceHistory.Count; i++)
			{
				DiceHistory[i].UpdateDiceObject(DeltaTime);
			}
		}
		int result = -1;
		RollTimer += DeltaTime;
		if (RollTimer > 0.06f && !HasStoppedRoll)
		{
			RollTimer = 0f;
			int lastFrameValue = LastFrameValue;
			while (lastFrameValue == LastFrameValue)
			{
				LastFrameValue = Game1.Rnd.Next(0, 9);
			}
			bool flag = false;
			for (int j = 0; j < DiceHistory.Count; j++)
			{
				if (!DiceHistory[j].bActive && !flag)
				{
					DiceHistory[j].Activate(LastFrameValue, IsPermanent: false);
					DiceObject value = DiceHistory[DiceHistory.Count - 1];
					DiceHistory[DiceHistory.Count - 1] = DiceHistory[j];
					DiceHistory[j] = value;
				}
			}
			SetDrawOriginToCentre();
			result = ((LastFrameValue >= 6) ? Game1.Rnd.Next(0, 6) : LastFrameValue);
		}
		if (CanStopDice && player.player.touchinput.MultiTouchTapArray[0].X > 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, scale, DiceHistory[0].DrawRect.Width, DiceHistory[0].DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]))
		{
			player.player.touchinput.MultiTouchTapArray[0].X = -10000f;
			PlayerStoppedRoll = true;
		}
		return result;
	}

	public void DrawRollingDice(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < DiceHistory.Count; i++)
		{
			if (DiceHistory[i].bActive)
			{
				DiceHistory[i].DrawDiceObject(pointspritebatch, Offset + vLocation);
			}
		}
	}
}
