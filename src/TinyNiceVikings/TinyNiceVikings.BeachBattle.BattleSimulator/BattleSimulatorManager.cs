using System;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.BeachBattle.BattleSimulator;

internal class BattleSimulatorManager
{
	internal static bool PlayerWon_StaticCop;

	internal static bool PlayerDraw_StaticCop;

	public bool DoBattle(TownName towntoDoBattleIn, Army playerArmy, out bool WasDraw, out int PlayerUnitsThatSurvived, out int EnemyUnitsThatSurvived, Army EnemyArmy, out float RamainingPlayerARmyAsPercent, out float RemainingEnemyArmyAsPercent, bool IsLandBattle = false)
	{
		PlayerUnitsThatSurvived = 0;
		EnemyUnitsThatSurvived = 0;
		RamainingPlayerARmyAsPercent = 1f;
		RemainingEnemyArmyAsPercent = 1f;
		if (playerArmy.NumberOfStandardTroopsInArmy == 0)
		{
		}
		if (OponentManager.currentoponent.OpponentBoatArmy.NumberOfStandardTroopsInArmy == 0)
		{
		}
		if (IsLandBattle)
		{
			playerArmy.NumberOfStandardTroopsInArmy = playerArmy.LANDBATTLE_TotalUnits_IncludingHeroes;
			EnemyArmy.NumberOfStandardTroopsInArmy = EnemyArmy.LANDBATTLE_TotalUnits_IncludingHeroes;
		}
		bool flag = false;
		WasDraw = false;
		float num = 1f + Math.Max((playerArmy.PVP_PrimaryUnit.Critical - 1f) * 0.33f, 0f);
		decimal num2 = (decimal)(playerArmy.PVP_PrimaryUnit.AttackDmg * num);
		decimal num3 = (decimal)EnemyArmy.PVP_PrimaryUnit.AttackDmg * (decimal)(1f + Math.Max((EnemyArmy.PVP_PrimaryUnit.Critical - 1f) * 0.33f, 0f));
		decimal num4 = (decimal)playerArmy.PVP_PrimaryUnit.Evade * (decimal)playerArmy.NumberOfStandardTroopsInArmy;
		decimal num5 = (decimal)EnemyArmy.PVP_PrimaryUnit.Evade * (decimal)EnemyArmy.NumberOfStandardTroopsInArmy;
		float num6 = (float)(num4 - num3);
		float num7 = (float)(num5 - num2);
		PlayerWon_StaticCop = false;
		PlayerDraw_StaticCop = false;
		if (num6 > num7)
		{
			flag = true;
			PlayerWon_StaticCop = false;
		}
		else if (num6 < num7)
		{
			flag = false;
			PlayerWon_StaticCop = true;
		}
		else
		{
			WasDraw = true;
			PlayerDraw_StaticCop = true;
		}
		float num8 = 200f;
		if (1 == 0)
		{
			PlayerUnitsThatSurvived = 0;
			EnemyUnitsThatSurvived = 0;
			RamainingPlayerARmyAsPercent = 1f;
			RemainingEnemyArmyAsPercent = 1f;
			RamainingPlayerARmyAsPercent = num6 / (float)num4;
			RemainingEnemyArmyAsPercent = num7 / (float)num5;
			if (RamainingPlayerARmyAsPercent > 1f || RemainingEnemyArmyAsPercent > 1f)
			{
				throw new Exception("DHITDBDBSPDUGS GARBAGE VALUES");
			}
			if (RamainingPlayerARmyAsPercent < 0f)
			{
				RamainingPlayerARmyAsPercent = 0f;
			}
			if (RemainingEnemyArmyAsPercent < 0f)
			{
				RemainingEnemyArmyAsPercent = 0f;
			}
			PlayerUnitsThatSurvived = (int)Math.Round((float)playerArmy.NumberOfStandardTroopsInArmy - (float)playerArmy.NumberOfStandardTroopsInArmy * RamainingPlayerARmyAsPercent);
			EnemyUnitsThatSurvived = (int)Math.Round((float)EnemyArmy.NumberOfStandardTroopsInArmy - (float)EnemyArmy.NumberOfStandardTroopsInArmy * RemainingEnemyArmyAsPercent);
		}
		else
		{
			float num9 = playerArmy.PVP_PrimaryUnit.AttackDmg + playerArmy.PVP_PrimaryUnit.Critical + playerArmy.PVP_PrimaryUnit.Evade;
			float num10 = EnemyArmy.PVP_PrimaryUnit.AttackDmg + EnemyArmy.PVP_PrimaryUnit.Critical + EnemyArmy.PVP_PrimaryUnit.Evade;
			if (num9 <= 0f)
			{
				num9 = 0f;
				RamainingPlayerARmyAsPercent = 0f;
			}
			else
			{
				RamainingPlayerARmyAsPercent = 1f - num10 / num9;
			}
			if (num10 <= 0f)
			{
				num10 = 0f;
				RemainingEnemyArmyAsPercent = 0f;
			}
			else
			{
				RemainingEnemyArmyAsPercent = 1f - num9 / num10;
			}
			if (!flag)
			{
				bool flag2 = true;
			}
			if (!flag && RemainingEnemyArmyAsPercent <= 0f)
			{
				RemainingEnemyArmyAsPercent = 0.1f;
			}
			if (!flag && RamainingPlayerARmyAsPercent >= 0f)
			{
				RamainingPlayerARmyAsPercent = 0f;
			}
			float num11 = num10 / num9;
			PlayerUnitsThatSurvived = (int)Math.Round((float)playerArmy.NumberOfStandardTroopsInArmy - (float)playerArmy.NumberOfStandardTroopsInArmy * num11);
			float num12 = num9 / num10;
			EnemyUnitsThatSurvived = (int)Math.Round((float)EnemyArmy.NumberOfStandardTroopsInArmy - (float)EnemyArmy.NumberOfStandardTroopsInArmy * num12);
		}
		if (WasDraw)
		{
			PlayerUnitsThatSurvived = (int)((float)playerArmy.NumberOfStandardTroopsInArmy * 0.5f);
		}
		if (PlayerUnitsThatSurvived < 0)
		{
			PlayerUnitsThatSurvived = 0;
		}
		if (EnemyUnitsThatSurvived < 0)
		{
			EnemyUnitsThatSurvived = 0;
		}
		if (flag)
		{
			EnemyUnitsThatSurvived = 0;
		}
		else if (!WasDraw)
		{
			PlayerUnitsThatSurvived = 0;
		}
		else
		{
			EnemyUnitsThatSurvived = 1;
			PlayerUnitsThatSurvived = 1;
		}
		if (PlayerUnitsThatSurvived == 0 && EnemyUnitsThatSurvived == 0)
		{
			if (flag)
			{
				PlayerUnitsThatSurvived = 1;
			}
			else if (!WasDraw)
			{
				EnemyUnitsThatSurvived = 1;
			}
		}
		return flag;
	}
}
