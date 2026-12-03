using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.World.VillageLine;

internal class VillageLine : GameObject
{
	private TEXTUREToDrawWith texturetouseForBase;

	public VillageLine()
	{
		scale = SceneData.PixelScale;
		bActive = false;
	}

	public bool SetNewVillageLine(VillageLineType villagelinetype, ref float NextSpawnPoint, float ZDepthForNewPiece)
	{
		bool result = false;
		if (!bActive)
		{
			result = true;
			DistantLayerdObjectManager.SetNewObjectAtDistance(this, ref NextSpawnPoint, VillageLineData.GetVillageLineRectangle(villagelinetype, ref texturetouseForBase), ZDepthForNewPiece, WorldData.ClosestVillageLineSpawnGapMin, WorldData.ClosestVillageLineSpawnGapMax, WorldData.OceanHorizonHeight);
		}
		return result;
	}

	public bool UpdateVillageLine()
	{
		return DistantLayerdObjectManager.UpdateDistantLayerdObjectManagerGameObject(this);
	}

	public void DrawVillageLine(SpriteBatch pointspritebatch)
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
