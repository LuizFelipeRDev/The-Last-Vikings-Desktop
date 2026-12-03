using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.SalesMan;

internal class SiegeTowerInteriorFloor : GameObject
{
	public SiegeTowerInteriorFloor()
	{
		DrawRect = new Rectangle(2, 375, 184, 13);
		scale = 3f;
		DrawOrigin = new Vector2(DrawRect.Width, 1f);
		vLocation = new Vector2(SiregeTowerOverlayFrame.MaxLerpOn - 6f, SiegeTowerCharacter.SirgeTowerFloorHeight);
	}

	public void UpdateSiegeTowerInteriorFloor(float DeltaTime)
	{
	}

	public void DrawSiegeTowerInteriorFloor(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		DrawOrigin.X = DrawRect.Width;
		Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
		DrawOrigin.X *= 2f;
		Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
	}
}
