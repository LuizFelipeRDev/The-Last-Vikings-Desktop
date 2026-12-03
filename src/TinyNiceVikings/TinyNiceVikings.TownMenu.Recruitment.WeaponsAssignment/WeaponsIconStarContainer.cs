using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;

internal class WeaponsIconStarContainer
{
	private bool DoDraw;

	internal static int MaxStars = 5;

	private HeroIconStar[] herostars;

	public WeaponsIconStarContainer(PlayerInventory inventory, int WeaponIndex)
	{
		herostars = new HeroIconStar[MaxStars];
		if (WeaponIndex == -1)
		{
			DoDraw = false;
			return;
		}
		DoDraw = true;
		int currentUpgradeLevel = inventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].CurrentUpgradeLevel;
		for (int i = 0; i < herostars.Length; i++)
		{
			herostars[i] = new HeroIconStar(HasBeenEarned: true, i, i < currentUpgradeLevel, IsForWeapons: true);
		}
	}

	public void SetCount(PlayerInventory inventory, int WeaponIndex)
	{
		if (DoDraw)
		{
			int currentUpgradeLevel = inventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].CurrentUpgradeLevel;
			for (int i = 0; i < herostars.Length; i++)
			{
				herostars[i] = new HeroIconStar(HasBeenEarned: true, i, i < currentUpgradeLevel, IsForWeapons: true);
			}
		}
	}

	public void UpdateWeaponsIconStarContainer()
	{
	}

	public void DrawWeaponsIconStarContainer(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (DoDraw)
		{
			for (int i = 0; i < herostars.Length; i++)
			{
				herostars[i].DrawHeroStar(pointspritebatch, Offset);
			}
		}
	}
}
