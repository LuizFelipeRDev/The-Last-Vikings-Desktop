using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.World.DistantMountains;

internal class DistantMountains : GameObject
{
	private TEXTUREToDrawWith texturetouseForBase;

	public DistantMountains()
	{
		bActive = false;
		scale = SceneData.PixelScale;
	}

	public bool SetNewDistantMountains(DistantMountainType distantmountaintype, ref float NextSpawnPoint, float ZDepthForNewPiece)
	{
		bool result = false;
		if (!bActive)
		{
			result = true;
			DistantLayerdObjectManager.SetNewObjectAtDistance(this, ref NextSpawnPoint, DistantMountainsData.GetDistantMountainsRectangle(distantmountaintype, ref texturetouseForBase), ZDepthForNewPiece, WorldData.BigMountainSpawnGapMin, WorldData.BigMountainSpawnGapMax, WorldData.OceanHorizonHeight);
		}
		return result;
	}

	public bool UpdateDistantMountains()
	{
		return DistantLayerdObjectManager.UpdateDistantLayerdObjectManagerGameObject(this);
	}

	public void DrawDistantMountains(SpriteBatch pointspritebatch)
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
