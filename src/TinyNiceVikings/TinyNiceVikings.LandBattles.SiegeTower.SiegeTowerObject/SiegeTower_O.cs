using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.LandBattles.SiegeTower.SiegeTowerObject;

internal class SiegeTower_O : GameObject
{
	private Vector2 vscale;

	private List<SiegeTowerPiece> siegetowerpieces;

	public SiegeTower_O()
	{
		siegetowerpieces = new List<SiegeTowerPiece>();
		SiegeTowerPiece item = new SiegeTowerPiece();
		siegetowerpieces.Add(item);
		DrawRect = new Rectangle(861, 709, 163, 166);
		DrawOrigin = new Vector2(DrawRect.Width / 2, DrawRect.Height);
		vLocation = new Vector2(-330f, 0f);
		vscale = new Vector2(SceneData.PixelScale, SceneData.PixelScale);
		scale = 3f;
		SetZDepth(0.15f);
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref vLocation, GetZDepth());
	}

	public void UpdateSiegeTower_O()
	{
		for (int i = 0; i < siegetowerpieces.Count; i++)
		{
		}
	}

	public void DrawSiegeTower_O(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.CreepSheet, CheckCull: false);
	}
}
