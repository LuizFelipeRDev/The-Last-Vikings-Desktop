using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;

internal class WeaponImage : GameObject
{
	public int WeaponIndex;

	public WeaponImage(int _WeaponIndex, WeaponIconStatus weaponstatus)
	{
		WeaponIndex = _WeaponIndex;
		if (WeaponIndex == -1)
		{
			bActive = false;
		}
		else
		{
			DrawRect = WeaponData.GetWeaponRect((Weapon)WeaponIndex, weaponstatus == WeaponIconStatus.Broken);
		}
		scale = 2f;
		SetDrawOriginToCentre();
		switch (weaponstatus)
		{
		case WeaponIconStatus.Undiscovered_Black:
			SetAllColours(0f, 0f, 0f);
			SetAlpha(AlphaTargetOnly: false, 0.5f, 0.5f, 0.5f);
			break;
		case WeaponIconStatus.PreviouslyDiscovered_HoldingNone:
			SetAlpha(AlphaTargetOnly: false, 0.5f, 0.5f, 0.5f);
			break;
		}
	}

	public void UpodateWeaponImage(float DeltaTime)
	{
	}

	public void DrawWeaponImage(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet2, Offset);
	}
}
