using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.Barricade;

namespace TinyNiceVikings.BeachBattle.BarricadeTargetGame;

internal class BarricadeTargetController
{
	private static List<BarricadeTarget> barricadetargets;

	private int TotalVikingsThatCanFire;

	private int FireCount;

	private Vector2 BarricadeTopLeft;

	private Vector2 BarricadeBottomeRight;

	private Vector2 LastSpawnLocation;

	private bool GameHasStarted;

	private bool BarricadeHasBeenDestroyed;

	public BarricadeTargetController(List<CharacterRunThenJumpController> runAndJumpControllers, BarricadeObject barricade)
	{
		FireCount = 0;
		GameHasStarted = false;
		BarricadeTopLeft = barricade.TopLeft;
		BarricadeBottomeRight = barricade.BottomRight;
		if (barricadetargets == null)
		{
			barricadetargets = new List<BarricadeTarget>();
			for (int i = 0; i < 5; i++)
			{
				BarricadeTarget item = new BarricadeTarget();
				barricadetargets.Add(item);
			}
		}
		TotalVikingsThatCanFire = runAndJumpControllers.Count;
		for (int j = 0; j < barricadetargets.Count; j++)
		{
			barricadetargets[j].SetFlags(j < TotalVikingsThatCanFire);
		}
		barricadetargets[0].ActivateTarget(_IsFirstTarget: true, GetSpawnLocation(FirstSpawn: true));
	}

	public void StartGame()
	{
		GameHasStarted = true;
	}

	private Vector2 GetSpawnLocation(bool FirstSpawn = false)
	{
		bool flag = false;
		Vector2 vector = Vector2.Zero;
		int num = 0;
		while (!flag)
		{
			vector = new Vector2(Game1.Rnd.Next((int)BarricadeTopLeft.X, (int)BarricadeBottomeRight.X), Game1.Rnd.Next((int)BarricadeTopLeft.Y, (int)BarricadeBottomeRight.Y));
			if (FirstSpawn)
			{
				flag = true;
				continue;
			}
			num++;
			if (num > 10)
			{
				flag = true;
			}
			else if ((vector - LastSpawnLocation).Length() > 100f)
			{
				flag = true;
			}
		}
		LastSpawnLocation = vector;
		return LastSpawnLocation;
	}

	public void BarricadeWasDestroyed()
	{
		BarricadeHasBeenDestroyed = true;
		for (int i = 0; i < barricadetargets.Count; i++)
		{
			barricadetargets[i].DeactivateOnBarricadeDestruction();
		}
	}

	public bool UpdateBarricadeTargetController(float DeltaTime, Player player, float DefaultPlayerDamage, out bool Miss, out int DamageDoneForNewMode)
	{
		bool result = false;
		bool flag = false;
		DamageDoneForNewMode = 0;
		Miss = false;
		if (GameHasStarted)
		{
			// A single click or key press should only fire one shot, even
			// when several gate targets are on screen at the same time.
			bool inputAvailable = true;
			for (int i = 0; i < barricadetargets.Count; i++)
			{
				bool Miss2;
				int DamageDoneForNewMode2;
				bool inputConsumed;
				bool flag2 = barricadetargets[i].UpdateBarricadeTarget(DeltaTime, player, DefaultPlayerDamage, inputAvailable, out Miss2, out DamageDoneForNewMode2, out inputConsumed);
				if (inputConsumed)
				{
					inputAvailable = false;
				}
				if (Miss2)
				{
					Miss = true;
				}
				if (flag2)
				{
					DamageDoneForNewMode = DamageDoneForNewMode2;
					if (DamageDoneForNewMode > 0)
					{
						BarricadeHealthBar.DamagesForHits.Add(DamageDoneForNewMode);
					}
					result = true;
					FireCount++;
					if (FireCount < TotalVikingsThatCanFire)
					{
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			bool flag3 = false;
			for (int j = 0; j < barricadetargets.Count; j++)
			{
				if (!barricadetargets[j].IsActive && !flag3)
				{
					barricadetargets[j].ActivateTarget(_IsFirstTarget: false, GetSpawnLocation());
					flag3 = true;
				}
			}
			if (!flag3)
			{
				BarricadeTarget barricadeTarget = new BarricadeTarget();
				barricadeTarget.ActivateTarget(_IsFirstTarget: false, GetSpawnLocation());
				barricadetargets.Add(barricadeTarget);
			}
		}
		return result;
	}

	public void DraweBarricadeTargetController(SpriteBatch pointspritebatch)
	{
		if (GameHasStarted)
		{
			for (int i = 0; i < barricadetargets.Count; i++)
			{
				barricadetargets[i].DrawBarricadeTarget(pointspritebatch);
			}
			for (int j = 0; j < barricadetargets.Count; j++)
			{
				barricadetargets[j].PostDrawBarricadeTarget(pointspritebatch);
			}
		}
	}
}
