using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.Sky.SkyGradient;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.World.Ocean;

internal class OceanPiece : GameObject
{
	private WorldOffsetDistanceTileDraw worldoffsetdistancetiledraw;

	private GameObject BelndingOceanObject;

	private OceanType Currentoceantype;

	private int LayerIndex;

	private bool TransitionIsActive;

	private TEXTUREToDrawWith texturetouseForBase;

	private TEXTUREToDrawWith texturetouseForBlend;

	public OceanPiece(int _LayerIndex, int TotalLayers, ref float Yposition)
	{
		Currentoceantype = WorldLayoutData.CurrentlyActive_OceanType;
		LayerIndex = _LayerIndex;
		BelndingOceanObject = new GameObject();
		BelndingOceanObject.scale = scale;
		BelndingOceanObject.vLocation.Y = Yposition;
		TransitionIsActive = false;
		DrawRect = OceanData.GetRectangleForWaterSurface(LayerIndex, Currentoceantype, ref texturetouseForBase);
		scale = SceneData.PixelScale;
		vLocation.Y = Yposition;
		worldoffsetdistancetiledraw = new WorldOffsetDistanceTileDraw();
		float num = 1f - (float)LayerIndex / (float)TotalLayers;
		num *= WorldData.OceanMaxZDepth + (0f - WorldData.OceanMinZDepth_IsNegativeValueOrZero);
		num += WorldData.OceanMinZDepth_IsNegativeValueOrZero;
		SetZDepth(num);
		BelndingOceanObject.SetZDepth(num);
		Yposition += 10f * scale;
	}

	public void UpdateOceanPiece(float DeltaTime)
	{
		if (WorldLayoutData.CurrentlyActive_OceanType != Currentoceantype)
		{
			TransitionIsActive = true;
			Currentoceantype = WorldLayoutData.CurrentlyActive_OceanType;
			BelndingOceanObject.DrawRect = OceanData.GetRectangleForWaterSurface(LayerIndex, Currentoceantype, ref texturetouseForBlend);
			BelndingOceanObject.SetAlpha(AlphaTargetOnly: false, SkyGradientManager.DefaultBlendTime, 0f, 1f);
		}
		if (TransitionIsActive)
		{
			BelndingOceanObject.UpdateColours(DeltaTime);
			if (BelndingOceanObject.fAlpha == BelndingOceanObject.fTargetAlpha)
			{
				TransitionIsActive = false;
				DrawRect = OceanData.GetRectangleForWaterSurface(LayerIndex, Currentoceantype, ref texturetouseForBase);
				TransitionIsActive = false;
			}
		}
		worldoffsetdistancetiledraw.UpdatePositionForWorldOffsetDistanceTileDraw(this, ScrollOnXOnly: true);
		if (TransitionIsActive)
		{
			BelndingOceanObject.vLocation = vLocation;
		}
	}

	public void DrawOceanPiece(SpriteBatch pointspritebatch)
	{
		switch (texturetouseForBase)
		{
		case TEXTUREToDrawWith.Tex_VikingIslands:
			worldoffsetdistancetiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.vikingIslands, this, ScrollOnXOnly: true);
			break;
		case TEXTUREToDrawWith.Tex_VikingIslands2:
			worldoffsetdistancetiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.vikingIslands2, this, ScrollOnXOnly: true);
			break;
		case TEXTUREToDrawWith.EV_Tex_EventSheet:
			worldoffsetdistancetiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.EventSheet1, this, ScrollOnXOnly: true);
			break;
		case TEXTUREToDrawWith.Tex_VikingIslands3:
			worldoffsetdistancetiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.vikingIslands3, this, ScrollOnXOnly: true);
			break;
		}
		if (TransitionIsActive)
		{
			switch (texturetouseForBlend)
			{
			case TEXTUREToDrawWith.Tex_VikingIslands:
				worldoffsetdistancetiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.vikingIslands, BelndingOceanObject, ScrollOnXOnly: true);
				break;
			case TEXTUREToDrawWith.Tex_VikingIslands2:
				worldoffsetdistancetiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.vikingIslands2, BelndingOceanObject, ScrollOnXOnly: true);
				break;
			case TEXTUREToDrawWith.EV_Tex_EventSheet:
				worldoffsetdistancetiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.EventSheet1, BelndingOceanObject, ScrollOnXOnly: true);
				break;
			case TEXTUREToDrawWith.Tex_VikingIslands3:
				worldoffsetdistancetiledraw.DrawPositionForWorldOffsetDistanceTileDraw(pointspritebatch, AssetContainer.vikingIslands3, BelndingOceanObject, ScrollOnXOnly: true);
				break;
			case TEXTUREToDrawWith.Tex_LandBattle:
				break;
			}
		}
	}
}
