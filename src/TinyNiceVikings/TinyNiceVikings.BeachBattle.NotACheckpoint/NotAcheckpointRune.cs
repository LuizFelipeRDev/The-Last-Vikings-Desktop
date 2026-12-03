using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.BeachBattle.NotACheckpoint;

internal class NotAcheckpointRune : GameObject
{
	private GameObject Cycler;

	public NotAcheckpointRune()
	{
		DrawRect = new Rectangle(650, 68, 45, 50);
		scale = 3f;
		SetDrawOriginToCentre();
		DrawOrigin = new Vector2(0.5f, DrawRect.Height - 2);
		vLocation.X = 250f;
		Cycler = new GameObject();
		Cycler.DrawRect = new Rectangle(604, 68, 45, 50);
		Cycler.scale = scale;
		Cycler.DrawOrigin = DrawOrigin;
		Cycler.vLocation = vLocation;
	}

	public void UpdateNotAcheckpointRune(float DeltaTime)
	{
		Cycler.AlphaCycle(1f, 1f, 0.5f);
		Cycler.UpdateColours(DeltaTime);
	}

	public void DrawNotAcheckpointRune(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetThree);
		Cycler.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetThree);
	}
}
