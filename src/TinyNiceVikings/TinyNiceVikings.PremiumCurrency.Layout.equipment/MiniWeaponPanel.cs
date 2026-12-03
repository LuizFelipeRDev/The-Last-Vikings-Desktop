using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.PremiumCurrency.Layout.equipment;

internal class MiniWeaponPanel : GameObject
{
	private Rectangle PANEL_RECTANGLE = new Rectangle(112, 505, 34, 34);

	private WeaponImage weaponImage;

	private string weaponName;

	public MiniWeaponPanel(Weapon weaponIndex)
	{
		scale = SceneData.PixelScale;
		DrawRect = PANEL_RECTANGLE;
		SetWeapon(weaponIndex, WeaponIconStatus.Normal);
	}

	public void SetWeapon(Weapon weaponIndex, WeaponIconStatus iconStatus)
	{
		weaponName = WeaponData.GetWeaponName(weaponIndex);
		weaponImage = new WeaponImage((int)weaponIndex, iconStatus);
		weaponImage.scale *= 1.2f;
		weaponImage.vLocation.X = (float)PANEL_RECTANGLE.Width * scale / 2f;
		weaponImage.vLocation.Y = (float)PANEL_RECTANGLE.Height * scale / 2f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void UpdateWeaponPanel(float DeltaTime)
	{
		weaponImage.UpodateWeaponImage(DeltaTime);
	}

	public void DrawWeaponPanel(SpriteBatch pointspritebatch, Vector2 offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, offset);
		weaponImage.DrawWeaponImage(pointspritebatch, vLocation + offset);
	}
}
