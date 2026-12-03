using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.CampFire.CampFireStatue;

internal class StatuePiece : GameObject
{
	private int Frame;

	public StatuePiece(int Index)
	{
		switch (Index)
		{
		case 0:
			DrawRect = CampFireStatueData.GetRectForRightFoot(ref DrawOrigin);
			break;
		case 1:
			DrawRect = CampFireStatueData.GetRectForLeftFoot(ref DrawOrigin);
			break;
		case 2:
			DrawRect = CampFireStatueData.GetRectForLowerBody(ref DrawOrigin);
			break;
		case 3:
			DrawRect = CampFireStatueData.GetRectForUpperBody(ref DrawOrigin);
			break;
		case 4:
			DrawRect = CampFireStatueData.GetRectForLeftHand(ref DrawOrigin);
			break;
		case 5:
			DrawRect = CampFireStatueData.GetRectForRightHand(ref DrawOrigin);
			break;
		case 6:
			DrawRect = CampFireStatueData.GetRectForLowerHead(ref DrawOrigin);
			break;
		case 7:
			DrawRect = CampFireStatueData.GetRectForUpperHeadLeft(ref DrawOrigin);
			break;
		case 8:
			DrawRect = CampFireStatueData.GetRectForUpperHeadRight(ref DrawOrigin);
			break;
		case 9:
			DrawRect = CampFireStatueData.GetRectForHelmetLeft(ref DrawOrigin);
			break;
		case 10:
			DrawRect = CampFireStatueData.GetRectForHelmetRight(ref DrawOrigin);
			break;
		case 11:
			DrawRect = CampFireStatueData.GetRectForTorchBase(ref DrawOrigin);
			break;
		case 12:
			DrawRect = CampFireStatueData.GetRectForTorchTop(ref DrawOrigin);
			break;
		}
		scale = 3f;
		vLocation = new Vector2(-60f, 0f);
	}

	public void UpdateStatuePiece()
	{
	}

	public void DrawStatuePiece(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetThree);
	}
}
