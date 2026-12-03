using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.World.TreeLine;

internal class TreeLine : GameObject
{
	private TEXTUREToDrawWith texturetouseForBase;

	private WorldOffsetDistanceTileDraw worldoffsetdistancetiledraw;

	public TreeLineType newtreelinetype;

	private LerpHandler_Float lerper;

	private bool LerpingOff;

	public TreeLine(TreeLineType treelinetype)
	{
		worldoffsetdistancetiledraw = new WorldOffsetDistanceTileDraw();
		vLocation = new Vector2(0f, WorldData.OceanHorizonHeight);
		newtreelinetype = treelinetype;
		DrawRect = TreeLineData.GetTreeLineRectangle(treelinetype, ref texturetouseForBase);
		scale = SceneData.PixelScale;
		DrawOrigin.Y = DrawRect.Height;
		SetZDepth(WorldData.TreeLineDepth);
		lerper = new LerpHandler_Float();
		LerpingOff = false;
	}

	public void SetNewTreeLineType(TreeLineType _newtreelinetype)
	{
		newtreelinetype = _newtreelinetype;
		lerper.SetLerp(SetStartingSize: false, 0f, (float)DrawRect.Height * scale * 2f * Sengine.ScreenRatioUpwardsMultiplier.Y, 0.3f);
		LerpingOff = true;
	}

	public void UpdateTreeLine(float DeltaTime)
	{
		worldoffsetdistancetiledraw.UpdatePositionForWorldOffsetDistanceTileDraw(this);
		lerper.UpdateLerpHandler(DeltaTime);
		if (LerpingOff && lerper.Value > (float)DrawRect.Height * scale * Sengine.ScreenRatioUpwardsMultiplier.Y)
		{
			DrawRect = TreeLineData.GetTreeLineRectangle(newtreelinetype, ref texturetouseForBase);
			scale = SceneData.PixelScale;
			DrawOrigin.Y = DrawRect.Height;
			LerpingOff = false;
			lerper.SetLerp(SetStartingSize: false, 0f, 0f, 0.2f);
		}
		vLocation.Y = WorldData.OceanHorizonHeight + lerper.Value;
	}

	public void DrawTreeLine(SpriteBatch pointspritebatch)
	{
		switch (texturetouseForBase)
		{
		case TEXTUREToDrawWith.Tex_VikingIslands:
			worldoffsetdistancetiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.vikingIslands, this, ScrollOnXOnly: true);
			break;
		case TEXTUREToDrawWith.Tex_VikingIslands3:
			worldoffsetdistancetiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.vikingIslands3, this, ScrollOnXOnly: true);
			break;
		case TEXTUREToDrawWith.EV_Tex_EventSheet:
			worldoffsetdistancetiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.EventSheet1, this, ScrollOnXOnly: true);
			break;
		default:
			worldoffsetdistancetiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.vikingIslands2, this, ScrollOnXOnly: true);
			break;
		}
	}
}
