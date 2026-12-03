using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.PCVersion;

internal class PC_Cursor : GameObject
{
	public PC_Cursor()
	{
		DrawRect = new Rectangle(155, 925, 7, 11);
		DrawOrigin = new Vector2(0.5f, 0.5f);
		scale = AssetContainer.TextScaleTwo;
	}

	public void UpdatePC_Cursor(Player player)
	{
		vLocation = player.MousePosition;
		if (vLocation.X < 0f)
		{
			bActive = false;
		}
		else
		{
			bActive = true;
		}
	}

	public void DrawPC_Cursor(SpriteBatch pointspritebatch, Player player)
	{
		if (bActive)
		{
			player.UpdateMouse();
			vLocation = player.MousePosition;
			Draw(pointspritebatch, AssetContainer.UISheet);
		}
	}
}
