using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.World.ClosestIsland;

internal class CloseIsland : GameObject
{
	private TEXTUREToDrawWith texturetouseForBase;

	public CloseIsland()
	{
		bActive = false;
		scale = SceneData.PixelScale;
	}

	public bool SetNewIsland(ClosestIslandType worldislandtype, ref float NextSpawnPoint, float ZDepthForNewPiece)
	{
		bool result = false;
		if (!bActive)
		{
			result = true;
			DistantLayerdObjectManager.SetNewObjectAtDistance(this, ref NextSpawnPoint, IslandData.GetClosestIslandRectangle(worldislandtype, ref texturetouseForBase), ZDepthForNewPiece, WorldData.ClosestIslandSpawnGapMin, WorldData.ClosestIslandSpawnGapMax, WorldData.OceanHorizonHeight);
		}
		return result;
	}

	public bool UpdateCloseIsland()
	{
		return DistantLayerdObjectManager.UpdateDistantLayerdObjectManagerGameObject(this);
	}

	public void DrawCloseIsland(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			switch (texturetouseForBase)
			{
			case TEXTUREToDrawWith.Tex_VikingIslands:
				WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.vikingIslands, CheckCull: false, UseZDepthForScale: false, XOnly: true);
				break;
			case TEXTUREToDrawWith.Tex_VikingIslands3:
				WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.vikingIslands3, CheckCull: false, UseZDepthForScale: false, XOnly: true);
				break;
			case TEXTUREToDrawWith.EV_Tex_EventSheet:
				WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.EventSheet1, CheckCull: false, UseZDepthForScale: false, XOnly: true);
				break;
			default:
				WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.vikingIslands2, CheckCull: false, UseZDepthForScale: false, XOnly: true);
				break;
			}
		}
	}
}
