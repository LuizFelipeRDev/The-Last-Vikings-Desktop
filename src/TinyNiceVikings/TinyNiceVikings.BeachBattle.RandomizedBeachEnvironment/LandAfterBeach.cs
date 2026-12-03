using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.RandomizedBeachEnvironment;

internal class LandAfterBeach
{
	private List<GameObject> pieces;

	private List<GameObject> Toppieces;

	private TEXTUREToDrawWith texturetouse;

	private bool SkipTopEdge;

	public LandAfterBeach(float XPosition, BattleFieldGroundType battlefieldgroundtype, BattleFieldTopEdgeType topedgetype)
	{
		texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		float num = XPosition;
		pieces = new List<GameObject>();
		GameObject gameObject;
		for (; num < (float)BeachBattleManager.ShoreEndPoint; num += gameObject.scale * (float)gameObject.DrawRect.Width)
		{
			gameObject = new GameObject
			{
				scale = SceneData.PixelScale,
				DrawRect = LayerPiecesData.GetrectForGroundType(battlefieldgroundtype, ref texturetouse),
				vLocation = 
				{
					X = num
				}
			};
			gameObject.vLocation.Y += 2f;
			pieces.Add(gameObject);
		}
		num = XPosition;
		SkipTopEdge = false;
		if (topedgetype == BattleFieldTopEdgeType.None)
		{
			SkipTopEdge = true;
		}
		if (!SkipTopEdge)
		{
			Toppieces = new List<GameObject>();
			GameObject gameObject2;
			for (; num < (float)BeachBattleManager.ShoreEndPoint; num += gameObject2.scale * (float)gameObject2.DrawRect.Width)
			{
				gameObject2 = new GameObject();
				gameObject2.scale = SceneData.PixelScale;
				gameObject2.DrawRect = LayerPiecesData.GetBattleFieldTopEdgeType(topedgetype, ref gameObject2.DrawOrigin, ref texturetouse);
				gameObject2.vLocation.X = num;
				Toppieces.Add(gameObject2);
			}
		}
	}

	public void DrawLandAfterBeach(SpriteBatch pointspritebatch)
	{
		foreach (GameObject piece in pieces)
		{
			switch (texturetouse)
			{
			case TEXTUREToDrawWith.Tex_VikingIslands:
				piece.WorldOffsetDraw(pointspritebatch, AssetContainer.vikingIslands);
				break;
			case TEXTUREToDrawWith.Tex_VikingIslands3:
				piece.WorldOffsetDraw(pointspritebatch, AssetContainer.vikingIslands3);
				break;
			case TEXTUREToDrawWith.EV_Tex_EventSheet:
				piece.WorldOffsetDraw(pointspritebatch, AssetContainer.EventSheet1);
				break;
			default:
				piece.WorldOffsetDraw(pointspritebatch, AssetContainer.vikingIslands2);
				break;
			}
		}
		if (SkipTopEdge)
		{
			return;
		}
		foreach (GameObject toppiece in Toppieces)
		{
			switch (texturetouse)
			{
			case TEXTUREToDrawWith.Tex_VikingIslands:
				toppiece.WorldOffsetDraw(pointspritebatch, AssetContainer.vikingIslands);
				break;
			case TEXTUREToDrawWith.Tex_VikingIslands3:
				toppiece.WorldOffsetDraw(pointspritebatch, AssetContainer.vikingIslands3);
				break;
			case TEXTUREToDrawWith.EV_Tex_EventSheet:
				toppiece.WorldOffsetDraw(pointspritebatch, AssetContainer.EventSheet1);
				break;
			default:
				toppiece.WorldOffsetDraw(pointspritebatch, AssetContainer.vikingIslands2);
				break;
			}
		}
	}
}
