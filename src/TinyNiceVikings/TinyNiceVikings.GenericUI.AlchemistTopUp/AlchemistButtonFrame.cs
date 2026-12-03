using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI.AlchemistTopUp;

internal class AlchemistButtonFrame : GameObject
{
	private GameObject LeftSide;

	public AlchemistButtonFrame()
	{
		LeftSide = new GameObject();
		LeftSide.scale = 3f;
		LeftSide.DrawRect = new Rectangle(152, 388, 36, 40);
		LeftSide.SetDrawOriginToCentre();
		LeftSide.DrawOrigin.X = 35f;
		DrawRect = new Rectangle(156, 388, 36, 40);
		scale = 3f;
		SetDrawOriginToCentre();
		DrawOrigin.X = 1f;
	}

	public void DrawAlchemistButtonFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		LeftSide.Draw(pointspritebatch, AssetContainer.UISheetThree, Offset + vLocation);
		Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
	}
}
