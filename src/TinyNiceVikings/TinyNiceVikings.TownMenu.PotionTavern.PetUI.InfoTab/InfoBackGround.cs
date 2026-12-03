using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.TownMenu.PotionTavern.PetUI.InfoTab;

internal class InfoBackGround : GameObject
{
	private Vector2 vScale;

	public InfoBackGround()
	{
		DrawRect = Game1.WHitePixelRect;
		vScale = new Vector2(200f, 768f);
	}

	public void UpdateInfoBackGround()
	{
	}

	public void DrawInfoBackGround()
	{
	}
}
