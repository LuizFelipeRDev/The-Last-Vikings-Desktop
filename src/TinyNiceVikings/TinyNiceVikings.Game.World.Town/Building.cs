using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.World.Town;

internal class Building : GameObject
{
	public Building()
	{
		bActive = false;
		SetZDepth(WorldData.ClosestVillageLineZDepthMax);
		scale = SceneData.PixelScale;
	}

	public bool SetUpBuilding(BuildingData buildingdata, int XPosForTown)
	{
		bool result = false;
		if (!bActive)
		{
			DrawRect = TownPieceData.GetDrawRectforTownPiece(buildingdata.townstructure);
			vLocation.X = buildingdata.OffsetFromX;
			result = true;
			bActive = true;
			SetDrawOriginToCentre();
			if (buildingdata.townstructure == TownStructure.Waterwreck01 || buildingdata.townstructure == TownStructure.Waterwreck02 || buildingdata.townstructure == TownStructure.Castlewithriver || buildingdata.townstructure == TownStructure.Pond01)
			{
				DrawOrigin.Y = DrawRect.Height;
			}
			else if (buildingdata.townstructure == TownStructure.Boat || buildingdata.townstructure == TownStructure.Vikingboat || buildingdata.townstructure == TownStructure.Boat02 || buildingdata.townstructure == TownStructure.Boat03 || buildingdata.townstructure == TownStructure.Waterwreck01 || buildingdata.townstructure == TownStructure.Waterwreck02 || buildingdata.townstructure == TownStructure.Shipwreck03 || buildingdata.townstructure == TownStructure.Rightriver)
			{
				DrawOrigin.Y = DrawRect.Height - 2;
			}
			else if (buildingdata.townstructure == TownStructure.Shipwreck01 || buildingdata.townstructure == TownStructure.Leftriver)
			{
				DrawOrigin.Y = DrawRect.Height - 3;
			}
			else if (buildingdata.townstructure == TownStructure.Woodenhouse01)
			{
				DrawOrigin.Y = DrawRect.Height - 4;
			}
			else if (buildingdata.townstructure == TownStructure.Boat04)
			{
				DrawOrigin.Y = DrawRect.Height - 5;
			}
			else if (buildingdata.townstructure == TownStructure.Jetty)
			{
				DrawOrigin.Y = DrawRect.Height - 6;
			}
			else if (buildingdata.townstructure == TownStructure.CowRight || buildingdata.townstructure == TownStructure.HorseLeft || buildingdata.townstructure == TownStructure.Whitecastle || buildingdata.townstructure == TownStructure.Redwidehouse)
			{
				DrawOrigin.Y = DrawRect.Height + 1;
			}
			else if (buildingdata.townstructure == TownStructure.Bush02 || buildingdata.townstructure == TownStructure.Castlesandtower01 || buildingdata.townstructure == TownStructure.Whitesmallhouse || buildingdata.townstructure == TownStructure.Redmainhouse)
			{
				DrawOrigin.Y = DrawRect.Height + 2;
			}
			else if (buildingdata.townstructure == TownStructure.Fence || buildingdata.townstructure == TownStructure.Lighthouse || buildingdata.townstructure == TownStructure.Castle || buildingdata.townstructure == TownStructure.Bush01 || buildingdata.townstructure == TownStructure.Tower01 || buildingdata.townstructure == TownStructure.Brownwatermill || buildingdata.townstructure == TownStructure.Orangehouse01)
			{
				DrawOrigin.Y = DrawRect.Height + 4;
			}
			else if (buildingdata.townstructure == TownStructure.Tree02 || buildingdata.townstructure == TownStructure.Silhouette01 || buildingdata.townstructure == TownStructure.Silhouette02 || buildingdata.townstructure == TownStructure.Silhouette03 || buildingdata.townstructure == TownStructure.GiantTreehouse || buildingdata.townstructure == TownStructure.Silhouette04 || buildingdata.townstructure == TownStructure.Silhouette05 || buildingdata.townstructure == TownStructure.Bluewatermill || buildingdata.townstructure == TownStructure.Blueroofhouse02 || buildingdata.townstructure == TownStructure.Hay02)
			{
				DrawOrigin.Y = DrawRect.Height + 5;
			}
			else if (buildingdata.townstructure == TownStructure.WallFlag)
			{
				DrawOrigin.Y = DrawRect.Height + 14;
			}
			else
			{
				DrawOrigin.Y = DrawRect.Height + 3;
			}
			vLocation.Y = WorldData.OceanHorizonHeight;
			vLocation.Y += 1f;
			vLocation.X += XPosForTown;
			vLocation.X = (int)vLocation.X;
		}
		return result;
	}

	public void UpdateBuilding()
	{
		if (bActive && RenderMath.TranslateWorldOffsetDistanceToScreenSpace(this, XOnly: true).X + (float)DrawRect.Width * scale < 0f)
		{
			bActive = false;
		}
	}

	public void DrawnBuilding(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.vikingIslands, CheckCull: false);
		}
	}
}
