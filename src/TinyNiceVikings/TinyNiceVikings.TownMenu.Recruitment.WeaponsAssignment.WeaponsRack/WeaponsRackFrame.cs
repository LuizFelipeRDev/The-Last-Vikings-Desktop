using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack;

internal class WeaponsRackFrame : GameObject
{
	private WeaponsGrid weaponsgrid;

	private BrownHoleFiller brownholefiller;

	private WeaponGridFilter weaponsgridfilter;

	public WeaponsRackFrame(float ParentScale, PlayerInventory playerinventory)
	{
		DrawRect = new Rectangle(811, 389, 213, 121);
		DrawOrigin.Y = 170f;
		scale = ParentScale;
		brownholefiller = new BrownHoleFiller(scale);
		weaponsgridfilter = new WeaponGridFilter(ViewType.Equipped, playerinventory);
		weaponsgrid = new WeaponsGrid(weaponsgridfilter, playerinventory, ViewType.Equipped);
	}

	public void UpdateWeaponsRackFrame(float DeltaTime)
	{
	}

	public void PreDrawWeaponsRackFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		brownholefiller.DrawBrownHoleFiller(pointspritebatch, Offset + vLocation);
	}

	public void DrawWeaponsRackFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
