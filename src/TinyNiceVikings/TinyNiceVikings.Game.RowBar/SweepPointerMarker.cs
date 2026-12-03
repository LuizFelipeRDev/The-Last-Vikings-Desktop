using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.RowBar.SweepPointer;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.RowBar;

internal class SweepPointerMarker : AnimatedGameObject
{
	private Vector2 vScale;

	private BlueBar bluebar;

	public SweepPointerMarker(float Ypos)
	{
		DrawRect = new Rectangle(270, 288, 8, 18);
		vScale = new Vector2(SceneData.PixelScale, SceneData.PixelScale);
		SetUpAnimation(DrawRect, 6, StartOnRandomFrame: true, 0.1f, 0.1f, Game1.Rnd);
		DrawOrigin.Y = (float)DrawRect.Height * 0.5f;
		vLocation.Y = Ypos + 13f;
		bluebar = new BlueBar();
	}

	public void SetUpNewBar()
	{
		SetAlpha(AlphaTargetOnly: true, 0.1f, 0f, 1f);
	}

	public void Resetbar()
	{
		SetAlpha(AlphaTargetOnly: true, 0.2f, 1f, 0f);
	}

	public void UpdateSweepPointerMarker(float DeltaTime)
	{
		bluebar.UpdateBlueBar(DeltaTime);
		UpdateAnimation(DeltaTime);
		UpdateColours(DeltaTime);
	}

	public void DrawSweepPointer(SpriteBatch pointspritebatch, Vector2 OffsetIncludingDistanceAlongBar, float XpositionOfBar, int SweepDirection)
	{
		bluebar.drawBlueBar(pointspritebatch, XpositionOfBar, OffsetIncludingDistanceAlongBar + vLocation, fAlpha);
		Draw(pointspritebatch, AssetContainer.UISheet, OffsetIncludingDistanceAlongBar, new Vector2(vScale.X * (float)SweepDirection, vScale.Y * fAlpha));
	}
}
