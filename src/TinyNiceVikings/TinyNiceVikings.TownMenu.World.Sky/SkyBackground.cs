using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.Sky;

internal class SkyBackground : GameObject
{
	private Vector2 VScale;

	private bool ShowingMercenearyColours;

	public SkyBackground()
	{
		DrawRect = new Rectangle(1023, 261, 1, 512);
		SetDrawOriginToCentre();
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight / 2f;
		DrawOrigin.X = 0.5f;
		VScale = new Vector2(Sengine.ReferenceScreenRes.X * 11f, SceneData.PixelScale);
		vLocation.X = -3500f;
		vLocation.Y = 0f;
		SetZDepth(SceneData.ZDepthSky);
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref vLocation, GetZDepth());
		vLocation.Y += 20f * Sengine.UltraWideSreenUpwardsMultiplier;
		vLocation.Y -= 20f;
		ShowingMercenearyColours = false;
	}

	public void UpdateSkyBackGround(float DeltaTime)
	{
		if (menuStateManager.menustate == MenuState.Mercenaries && !ShowingMercenearyColours)
		{
			ShowingMercenearyColours = true;
			SetColours(TargetColoursOnly: true, 2.5f, 1f, 1f, 1f, 0.7f, 0.9f, 0.7f);
		}
		else if (menuStateManager.menustate != MenuState.Mercenaries && ShowingMercenearyColours)
		{
			SetColours(TargetColoursOnly: true, 1f, 1f, 1f, 1f, 1f, 1f, 1f);
			ShowingMercenearyColours = false;
		}
		UpdateColours(DeltaTime);
	}

	public void DrawSkyBackground(SpriteBatch pointspritebatch)
	{
		vLocation.X = Sengine.WorldOriginandScale.X;
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, UseVectorScale: true, VScale, CheckCull: false);
	}
}
