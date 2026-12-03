using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.BarricadeTargetGame;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.BeachBattle.Barricade;

internal class BarricadeAttackController
{
	private PVPBattleProjectileManager projectileManager;

	private List<int> VikingsLeftToFire;

	private List<Weapon> weaponSelectionList;

	private bool AttacksAreActive;

	private float AttackTimer;

	private bool ForceEndDueToMiss_onTheLastViking;

	private bool AllFired;

	private float HackTimer;

	private bool HasExecutedHackTimer;

	public void StartBarricadeAttackController(List<CharacterRunThenJumpController> runAndJumpControllers, Player player)
	{
		HasExecutedHackTimer = false;
		AllFired = false;
		projectileManager = new PVPBattleProjectileManager();
		VikingsLeftToFire = new List<int>();
		for (int i = 0; i < runAndJumpControllers.Count; i++)
		{
			VikingsLeftToFire.Add(i);
		}
		weaponSelectionList = new List<Weapon>();
		if (GameFlags.IsValentines)
		{
			weaponSelectionList.Add(Weapon.EV_Roses);
			weaponSelectionList.Add(Weapon.PET_Heart);
		}
		else
		{
			for (int j = 0; j < player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count; j++)
			{
				if (player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[j].X > -1)
				{
					weaponSelectionList.Add((Weapon)player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[j].X);
				}
			}
		}
		if (weaponSelectionList.Count == 0)
		{
			weaponSelectionList.Add(Weapon.BattleAxe);
		}
		AttacksAreActive = true;
		AttackTimer = 1f;
	}

	private void SetAttackTimer()
	{
		AttackTimer = Game1.Rnd.Next(300, 600);
		AttackTimer *= 0.001f;
	}

	public void UpdateBarricadeAttackController(float DeltaTime, List<CharacterRunThenJumpController> runAndJumpControllers, out bool BarricadeWasHit, out Vector2 HitLocation, out bool AllAttacksComplete, bool FiredAtBarricade, bool Miss)
	{
		AllAttacksComplete = false;
		HitLocation = Vector2.Zero;
		BarricadeWasHit = false;
		if (projectileManager != null)
		{
			projectileManager.UpdateProjectileManager_ForBaricade(DeltaTime, out BarricadeWasHit, out HitLocation);
			if (BarricadeWasHit && VikingsLeftToFire.Count == 0)
			{
				AllAttacksComplete = true;
				HasExecutedHackTimer = true;
			}
		}
		if (ForceEndDueToMiss_onTheLastViking)
		{
			ForceEndDueToMiss_onTheLastViking = false;
			AllAttacksComplete = true;
			HasExecutedHackTimer = true;
		}
		if (VikingsLeftToFire.Count == 0 && !HasExecutedHackTimer)
		{
			HackTimer += DeltaTime;
			if (HackTimer > 3f)
			{
				HasExecutedHackTimer = true;
				AllAttacksComplete = true;
			}
		}
		if (FlagSettings.UsenewTapBarricadeMode)
		{
			if (FiredAtBarricade)
			{
				FireNow(runAndJumpControllers, Miss);
			}
		}
		else if (AttacksAreActive && VikingsLeftToFire.Count > 0 && AttackTimer > 0f && VikingsLeftToFire.Count > 0)
		{
			AttackTimer -= DeltaTime;
			if (AttackTimer <= 0f)
			{
				FireNow(runAndJumpControllers, Miss: false);
			}
		}
	}

	private void FireNow(List<CharacterRunThenJumpController> runAndJumpControllers, bool Miss)
	{
		if (VikingsLeftToFire == null || (VikingsLeftToFire.Count == 0 && !ForceEndDueToMiss_onTheLastViking && !AllFired))
		{
			VikingsLeftToFire = new List<int>();
			for (int i = 0; i < runAndJumpControllers.Count; i++)
			{
				VikingsLeftToFire.Add(i);
			}
		}
		int index = Game1.Rnd.Next(0, VikingsLeftToFire.Count);
		SetAttackTimer();
		if (!Miss)
		{
			Vector2 targetPos = ((!FlagSettings.UsenewTapBarricadeMode) ? new Vector2(BarricadeObject.Xpos, Game1.Rnd.Next(-200, -50)) : TargetRenderableObject.LastTappedTarget);
			projectileManager.FirePorjectileAtBarricade(runAndJumpControllers[VikingsLeftToFire[index]]._charcter_ref.vLocation, weaponSelectionList[Game1.Rnd.Next(0, weaponSelectionList.Count)], targetPos);
		}
		VikingsLeftToFire.RemoveAt(index);
		if (Miss && VikingsLeftToFire.Count == 0)
		{
			ForceEndDueToMiss_onTheLastViking = true;
		}
		else if (VikingsLeftToFire.Count == 0)
		{
			AllFired = true;
		}
	}

	public void DrawBarricadeAttackController(SpriteBatch pointspritebatch)
	{
		if (projectileManager != null)
		{
			projectileManager.DrawPVPBattleProjectileManager(pointspritebatch);
		}
	}
}
