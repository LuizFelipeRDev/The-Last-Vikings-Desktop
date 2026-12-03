using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;

internal class RemainingBattleWearDisplay : GameObject
{
	private int BattlesRemaining;

	private int DefaultBattlesRemaining;

	public RemainingBattleWearDisplay(int WeaponIndex, ViewType viewtype, PlayerInventory playerinventory)
	{
		if (WeaponIndex > -1)
		{
			BattlesRemaining = playerinventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].BattlesRemainingUntilDestroyed;
			DefaultBattlesRemaining = WeaponData.GetNumberOfBattlesThisWeaponSurvivesFor((Weapon)WeaponIndex);
		}
		else
		{
			bActive = false;
		}
	}

	public void UpdateRemainingBattleWearDisplay(float DeltaTime)
	{
		if (!bActive)
		{
		}
	}

	public void DrawRemainingBattleWearDisplay(SpriteBatch pointspritebatch)
	{
		if (!bActive)
		{
		}
	}
}
