using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.PremiumCurrency.Layout.equipment;

internal class WeaponPanel : GameObject
{
	private Rectangle PANEL_RECTANGLE = new Rectangle(78, 650, 64, 64);

	private Rectangle RED_HAMMER_RECTANGLE = new Rectangle(984, 47, 17, 15);

	private WeaponImage weaponImage;

	private string weaponName;

	private GameObject redHammer;

	private bool isBroken = false;

	private bool isLocked = false;

	public WeaponPanel()
	{
		scale = SceneData.PixelScale;
		DrawRect = PANEL_RECTANGLE;
		redHammer = new GameObject();
		redHammer.DrawRect = RED_HAMMER_RECTANGLE;
		redHammer.scale = scale * 2f;
		redHammer.SetDrawOriginToCentre();
	}

	public void SetWeapon(Weapon weaponIndex, WeaponIconStatus iconStatus)
	{
		weaponName = WeaponData.GetWeaponName(weaponIndex);
		weaponImage = new WeaponImage((int)weaponIndex, iconStatus);
		weaponImage.scale *= 0.833f * scale;
		weaponImage.vLocation.X = (float)PANEL_RECTANGLE.Width * scale / 2f;
		weaponImage.vLocation.Y = ((float)PANEL_RECTANGLE.Height * scale / 2f + 5f * scale) * Sengine.ScreenRatioUpwardsMultiplier.Y;
		redHammer.vLocation = weaponImage.vLocation;
		isBroken = iconStatus == WeaponIconStatus.Broken;
	}

	public void SetToLocked()
	{
		isLocked = true;
		weaponImage.SetAllColours(0f, 0f, 0f);
	}

	public void UpdateWeaponPanel(float DeltaTime)
	{
		weaponImage.UpodateWeaponImage(DeltaTime);
	}

	public void DrawWeaponPanel(SpriteBatch pointspritebatch, Vector2 offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, offset);
		weaponImage.DrawWeaponImage(pointspritebatch, vLocation + offset);
		Vector2 location = vLocation + offset;
		location.X += (float)PANEL_RECTANGLE.Width * scale / 2f;
		location.Y += 8.33f * scale * Sengine.ScreenRatioUpwardsMultiplier.Y;
		TextFunctions.DrawJustifiedText(isLocked ? "???" : weaponName, scale, location, CommonData.FrameTextColor, 1f, CommonData.FrameTextFont, pointspritebatch);
		if (isBroken)
		{
			redHammer.fAlpha = FlashingAlpha.Medium.fAlpha * 0.5f + 0.5f;
			redHammer.Draw(pointspritebatch, AssetContainer.SpriteSheet2, vLocation + offset);
		}
	}
}
