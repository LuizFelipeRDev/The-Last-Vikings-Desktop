using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.World.Sky.Clouds;

internal class Clouds : GameObject
{
	private TEXTUREToDrawWith texturetouseForBase;

	public Clouds()
	{
		bActive = false;
		scale = SceneData.PixelScale;
	}

	public bool SetNewCloud(GameCloudType cloudtype, ref float NextSpawnPoint, float ZDepthForNewPiece)
	{
		bool result = false;
		if (!bActive)
		{
			result = true;
			DistantLayerdObjectManager.SetNewObjectAtDistance(this, ref NextSpawnPoint, CloudData.GetCloudRectangle(cloudtype, ref texturetouseForBase), ZDepthForNewPiece, WorldData.CloudsSpawnGapMin, WorldData.CloudsSpawnGapMax, WorldData.OceanHorizonHeight);
		}
		return result;
	}

	public bool UpdateClouds()
	{
		return DistantLayerdObjectManager.UpdateDistantLayerdObjectManagerGameObject(this);
	}

	public void DrawClouds(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			switch (texturetouseForBase)
			{
			case TEXTUREToDrawWith.Tex_VikingIslands:
				WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.vikingIslands, CheckCull: false, UseZDepthForScale: false, XOnly: true);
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
