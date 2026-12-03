using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.Barricade;

namespace TinyNiceVikings.BeachBattle.BarricadeTargetGame;

internal class BarricadeTargetGameManager
{
	private BarricadeTargetController targetmanager;

	private float DefaultPlayerDamage;

	private bool WaitingToStartGame;

	private float GameStartTimer;

	internal static float Critical;

	public BarricadeTargetGameManager(List<CharacterRunThenJumpController> runAndJumpControllers, BarricadeObject barricade, Player player)
	{
		DefaultPlayerDamage = player.playerarmy.armyinBoat.PrimaryUnit.AttackDmg;
		Critical = player.playerarmy.armyinBoat.PrimaryUnit.Critical;
		targetmanager = new BarricadeTargetController(runAndJumpControllers, barricade);
		WaitingToStartGame = false;
	}

	public void StartGame()
	{
		WaitingToStartGame = true;
		GameStartTimer = 0.8f;
	}

	public void BarricadeWasDestroyed()
	{
		targetmanager.BarricadeWasDestroyed();
	}

	public bool UpdateBarricadeTargetGameManager(float DeltaTime, Player player, out bool Miss, out int DamageDoneForNewMode)
	{
		if (WaitingToStartGame)
		{
			GameStartTimer -= DeltaTime;
			if (GameStartTimer < 0f)
			{
				WaitingToStartGame = false;
				targetmanager.StartGame();
			}
		}
		bool flag = targetmanager.UpdateBarricadeTargetController(DeltaTime, player, DefaultPlayerDamage, out Miss, out DamageDoneForNewMode);
		if (flag)
		{
			Console.WriteLine("shot fired");
		}
		return flag;
	}

	public void DrawBarricadeTargetGameManager(SpriteBatch pointspritebatch)
	{
		targetmanager.DraweBarricadeTargetController(pointspritebatch);
	}
}
