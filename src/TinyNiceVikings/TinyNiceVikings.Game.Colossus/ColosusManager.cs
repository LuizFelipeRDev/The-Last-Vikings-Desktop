using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.Colossus;

internal class ColosusManager
{
	private static int WaveForColosus;

	private static int TownIndexThatHeWillAppearAt;

	internal static bool ColosusActive;

	internal static bool ColosusHidingUI;

	internal static bool ColosusUNHIDEUI_NOW;

	internal static float ColosusBlockingMovementMultiplierier;

	private static ColosusMonster colosusmonster;

	private static bool ThieModeIsUsingTheColosus;

	private static int NewColosusrewardindex;

	private static bool ShowColosusDefeat;

	private static int ColosisDefeatedWave;

	private static int ColosusDefeatedTown;

	private static int DefeatedColossusRewardIndex;

	internal static void ResetColosus()
	{
		ColosusActive = false;
		ColosusHidingUI = false;
		ColosusBlockingMovementMultiplierier = 1f;
		ColosusUNHIDEUI_NOW = false;
		if (colosusmonster != null)
		{
			colosusmonster.bActive = false;
		}
	}

	public ColosusManager(Player player)
	{
		ShowColosusDefeat = false;
		if (colosusmonster != null)
		{
			ResetColosus();
		}
		ColosusBlockingMovementMultiplierier = 1f;
		ColosusHidingUI = false;
		if (RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame && FlagSettings.AllowGuardian)
		{
			ThieModeIsUsingTheColosus = true;
		}
		else
		{
			ThieModeIsUsingTheColosus = false;
		}
		ColosusActive = false;
		bool flag = false;
		bool flag2 = false;
		WaveForColosus = -1;
		TownIndexThatHeWillAppearAt = -1;
		if (ThieModeIsUsingTheColosus)
		{
			for (int i = 0; i < player.trophy_andworldprogress.trophiesandprogress_FullWave.Count; i++)
			{
				if (flag)
				{
					continue;
				}
				for (int j = 0; j < player.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses.Length; j++)
				{
					if (flag)
					{
						continue;
					}
					if (player.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses[j].ThisTownStatus == TOWNSTATUS.NeverTaken)
					{
						flag2 = true;
					}
					int num = TargetRewards.DoesThisLevelHaveASpecialTargetReward(i, j);
					if (num <= -1)
					{
						continue;
					}
					if (flag2)
					{
						NewColosusrewardindex = num;
						flag = true;
						TownIndexThatHeWillAppearAt = j;
						WaveForColosus = i;
						continue;
					}
					bool flag3 = false;
					for (int k = 0; k < player.trophy_andworldprogress.GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage.Count; k++)
					{
						if (player.trophy_andworldprogress.GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage[k].X == i && player.trophy_andworldprogress.GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage[k].Y == j)
						{
							flag3 = true;
						}
					}
					if (!flag3)
					{
						ShowColosusDefeat = true;
						ColosisDefeatedWave = i;
						ColosusDefeatedTown = j;
						DefeatedColossusRewardIndex = num;
					}
				}
			}
		}
		if (colosusmonster != null)
		{
			colosusmonster.StopTalking();
		}
	}

	internal static void CheckColosus(TownName townname, int Wave)
	{
		if (!ThieModeIsUsingTheColosus)
		{
			return;
		}
		if (townname == (TownName)TownIndexThatHeWillAppearAt)
		{
			if (WaveForColosus == Wave)
			{
				ColosusActive = true;
				colosusmonster = new ColosusMonster(townname, Wave, NewColosusrewardindex);
			}
		}
		else if (ShowColosusDefeat && townname == (TownName)ColosusDefeatedTown && Wave == ColosisDefeatedWave)
		{
			ColosusActive = true;
			colosusmonster = new ColosusMonster(townname, Wave, DefeatedColossusRewardIndex, ISForColosusDefeeat: true);
		}
	}

	public bool UpdateColosusManager(float DeltaTime, Player player)
	{
		if (ThieModeIsUsingTheColosus && colosusmonster != null)
		{
			bool result = false;
			if (ColosusActive && colosusmonster.UpdateColosusMonster(DeltaTime, player))
			{
				ColosusHidingUI = false;
				ColosusActive = false;
				ColosusUNHIDEUI_NOW = true;
			}
			if (ColosusHidingUI)
			{
				result = true;
			}
			return result;
		}
		return false;
	}

	public void DrawColosusManager(SpriteBatch pointspritebatch)
	{
		if (ThieModeIsUsingTheColosus && colosusmonster != null)
		{
			colosusmonster.DrawColosusMonster(pointspritebatch);
		}
	}
}
