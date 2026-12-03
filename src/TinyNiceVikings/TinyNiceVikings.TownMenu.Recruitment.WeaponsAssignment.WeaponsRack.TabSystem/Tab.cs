using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack.TabSystem;

internal class Tab : GameObject
{
	public bool IsCurrentlySelected;

	private GameObject Icon;

	public Tab(ViewType viewtype, bool _IsCurrentlySelected)
	{
		IsCurrentlySelected = _IsCurrentlySelected;
		Icon = new GameObject();
		Icon.DrawRect = getIconRect(viewtype);
	}

	private Rectangle getIconRect(ViewType viewtype)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (viewtype)
		{
		case ViewType.WeaponsRack_All:
			result = new Rectangle(996, 671, 11, 5);
			break;
		case ViewType.WeaponsRack_ByDamage:
			result = new Rectangle(1006, 677, 7, 9);
			break;
		case ViewType.WeaponsRack_ByDefence:
			result = new Rectangle(996, 677, 9, 9);
			break;
		case ViewType.WeaponsRack_ByRange:
			result = new Rectangle(1014, 677, 9, 9);
			break;
		}
		return result;
	}

	public void SetRectangle()
	{
		if (IsCurrentlySelected)
		{
			DrawRect = new Rectangle(935, 656, 21, 20);
		}
		else
		{
			DrawRect = new Rectangle(935, 640, 21, 14);
		}
	}

	public void ModifySelected(bool DeseletctDoNotSelect)
	{
	}

	public void UpdateTab()
	{
	}

	public void DrawTap(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
