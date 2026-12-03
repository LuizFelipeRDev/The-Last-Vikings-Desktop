using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Vallhalla.ValhallaData;

namespace TinyNiceVikings.Vallhalla.ValhallaEnvironment;

internal class VCloudLayer : GameObject
{
	private TEXTUREToDrawWith texturetouse;

	private Vector2 Position;

	private WorldOffsetDistanceTileDraw worldoffsettiledraw;

	public VCloudLayer()
	{
		DrawRect = ValahallaData.GetCloudRectangle();
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height + 50;
		vLocation = new Vector2(0f, 0f);
		scale = 2f;
		SetZDepth(0.8f);
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref vLocation, GetZDepth());
		Position = vLocation;
		worldoffsettiledraw = new WorldOffsetDistanceTileDraw();
	}

	public void UpdateVCloudLayer(float DeltaTIme)
	{
		vLocation.X -= DeltaTIme * 40f;
		worldoffsettiledraw.UpdatePositionForWorldOffsetDistanceTileDraw(this);
	}

	public void DrawVCloudLayer(SpriteBatch pointspritebatch)
	{
		worldoffsettiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.UISheetTwo, this);
	}
}
