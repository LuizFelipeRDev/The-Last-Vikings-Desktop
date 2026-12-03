using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.MapViewer.Icons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;

namespace TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;

internal class NewWeaponRevealComponent
{
	private NewRelicReveal newrelicreveal;

	public void AddWeapon(WeaponImage weaponimage)
	{
		if (newrelicreveal == null)
		{
			newrelicreveal = new NewRelicReveal(weaponimage);
		}
	}

	public bool UpdateNewWeaponRevealComponent(float DeltaTime)
	{
		return newrelicreveal.UpdateNewRelicReveal(DeltaTime);
	}

	public void DrawNewWeaponRevealComponent(SpriteBatch pointspritebatch, WeaponImage weaponimage, Vector2 Offset, Texture2D texture, bool IsGreen)
	{
		newrelicreveal.DrawNewRelicReveal(pointspritebatch, Offset - WeaponIconFrame.ExtraWidthOffset, texture, IsGreen);
	}
}
