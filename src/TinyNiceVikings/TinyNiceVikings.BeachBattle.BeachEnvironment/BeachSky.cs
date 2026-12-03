using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.BeachEnvironment;

internal class BeachSky : GameObject
{
	private Vector2 VScale;

	public BeachSky(SkyType skytype)
	{
		DrawRect = SkyPiecesData.SetUpSky(ref DrawOrigin, skytype);
		SetDrawOriginToCentre();
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight / 2f;
		VScale = new Vector2(Sengine.ReferenceScreenRes.X * 11f, SceneData.PixelScale);
		vLocation.X = -3500f;
		SetZDepth(SceneData.ZDepthSky);
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref vLocation, GetZDepth());
		vLocation.Y += 20f * Sengine.UltraWideSreenUpwardsMultiplier;
		vLocation.Y -= 20f;
	}

	public void UpdateBeachSky(float DeltaTime)
	{
		vLocation.Y = 0f;
		vLocation.Y += 30f * Sengine.UltraWideSreenUpwardsMultiplier;
		vLocation.Y -= 30f;
		SetZDepth(0.1f);
		vLocation.X = Sengine.WorldOriginandScale.X;
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref vLocation, GetZDepth());
	}

	public void DrawBeachSky(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.vikingIslands, UseVectorScale: true, VScale, CheckCull: false);
	}
}
