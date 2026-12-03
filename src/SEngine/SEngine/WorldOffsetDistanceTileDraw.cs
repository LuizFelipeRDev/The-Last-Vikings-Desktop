using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine;

public class WorldOffsetDistanceTileDraw
{
	private float WidthForCalculation;

	private GameObject ScreenResolutionGameObject;

	public WorldOffsetDistanceTileDraw()
	{
		ScreenResolutionGameObject = new GameObject();
		ScreenResolutionGameObject.DrawRect = new Rectangle(0, 0, (int)Sengine.ReferenceScreenRes.X, (int)Sengine.ReferenceScreenRes.Y);
	}

	public void UpdatePositionForWorldOffsetDistanceTileDraw(GameObject gameobject, bool ScrollOnXOnly = false, bool ScrollOnYOnly = false, bool TileOnX = true, bool TileOnYISNOTCODED = false)
	{
		RenderMath.TranslateWorldOffsetDistanceToScreenSpace(gameobject, out var TopLeft, out var _, ScrollOnXOnly, ScrollOnYOnly);
		WidthForCalculation = (float)gameobject.DrawRect.Width * gameobject.scale;
		WidthForCalculation *= 1f / gameobject.ZDepth_Inverted;
		int num = 0;
		if (TopLeft.X > 0f)
		{
			while (TopLeft.X > 0f - WidthForCalculation)
			{
				num++;
				gameobject.vLocation.X -= WidthForCalculation;
				TopLeft.X -= WidthForCalculation;
				if (num > 200)
				{
					break;
				}
			}
		}
		else if (TopLeft.X < 0f - WidthForCalculation * 2f)
		{
			while (TopLeft.X < 0f - WidthForCalculation * 2f)
			{
				gameobject.vLocation.X += WidthForCalculation;
				TopLeft.X += WidthForCalculation;
			}
		}
	}

	public void DrawPositionForWorldOffsetDistanceTileDraw(SpriteBatch pointspritebatch, Texture2D SpriteSheet, GameObject gameobject, bool ScrollOnXOnly = false, bool ScrollOnYOnly = false, float ScaleMultiplier = 1f)
	{
		RenderMath.TranslateWorldOffsetDistanceToScreenSpace(gameobject, out var TopLeft, out var _, ScrollOnXOnly, ScrollOnYOnly);
		float num = (float)gameobject.DrawRect.Width * gameobject.scale * (1f / gameobject.ZDepth_Inverted);
		float num2 = 0f;
		int num3 = 0;
		float num4 = TopLeft.X;
		for (float num5 = (float)gameobject.DrawRect.Width * gameobject.scale * Sengine.WorldOriginandScale.Z; num4 < Sengine.ReferenceScreenRes.X; num4 += num5)
		{
			gameobject.WorldOffsetDistanceDraw(pointspritebatch, SpriteSheet, CheckCull: false, UseZDepthForScale: false, ScrollOnXOnly, ScrollOnYOnly, ScaleMultiplier, num2);
			num3++;
			num2 += WidthForCalculation;
			TopLeft.X += num;
		}
	}
}
