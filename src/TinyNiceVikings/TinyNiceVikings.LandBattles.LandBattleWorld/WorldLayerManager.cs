using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Rendering;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.LandBattleWorld.PieceTypes;

namespace TinyNiceVikings.LandBattles.LandBattleWorld;

internal class WorldLayerManager
{
	private ZDepthDrawSorter zdepthdrawsorter;

	private List<WorldPieceBase> ElementsInThisLayer;

	private float NextSpawnPoint;

	private LayerGetterBase data_Getter;

	private int MinGap;

	private int MaxGap;

	private int GapSet;

	private bool Active;

	private float DepthMin;

	private float DepthMax;

	private int PieceType;

	private WorldLayerBehaviourType worldayertype;

	private float HorizonHeight;

	private float Scale;

	private bool HasForcedSpawnPointToPopulate;

	private int VerticalOriginShiftMin;

	private int VerticalOriginShiftMax;

	public WorldLayerManager(int NumberToCreate, float _Scale, float _HorizonHeight, bool _ForceCoverScreen = true)
	{
		HasForcedSpawnPointToPopulate = _ForceCoverScreen;
		Scale = _Scale;
		HorizonHeight = _HorizonHeight;
		zdepthdrawsorter = new ZDepthDrawSorter();
		NextSpawnPoint = 0f;
		ElementsInThisLayer = new List<WorldPieceBase>();
		for (int i = 0; i < NumberToCreate; i++)
		{
			WorldPieceBase item = new WorldPieceBase(_Scale);
			ElementsInThisLayer.Add(item);
		}
	}

	public void SetNewType(LayerGetterBase datagetter, int _PieceType, bool ThisLayerActive, float __DepthMin, float _DepthMax, Vector3 Tint, int GapSet, WorldLayerBehaviourType behaviour, int _MinGap, int _MaxGap, int _VerticalOriginShiftMin, int _VerticalOriginShiftMax)
	{
		PieceType = _PieceType;
		data_Getter = datagetter;
		Active = ThisLayerActive;
		DepthMin = __DepthMin;
		DepthMax = _DepthMax;
		worldayertype = behaviour;
		MinGap = _MinGap;
		MaxGap = _MaxGap;
		VerticalOriginShiftMin = _VerticalOriginShiftMin;
		VerticalOriginShiftMax = _VerticalOriginShiftMax;
		if (HasForcedSpawnPointToPopulate)
		{
			this.NextSpawnPoint = Sengine.WorldOriginandScale.X - 1f / (1f - DepthMax) * Sengine.WorldOriginandScale.Z * Sengine.ReferenceScreenRes.X;
			HasForcedSpawnPointToPopulate = true;
		}
		if ((worldayertype == WorldLayerBehaviourType.NoDistanceDraw || worldayertype == WorldLayerBehaviourType.DistanceDraw) && !HasForcedSpawnPointToPopulate)
		{
			HasForcedSpawnPointToPopulate = true;
			this.NextSpawnPoint = 0f - Sengine.ReferenceScreenRes.X / Sengine.WorldOriginandScale.Z;
		}
		switch (behaviour)
		{
		case WorldLayerBehaviourType.Sky_rearstretch:
		{
			WorldPieceBase_Sky item = new WorldPieceBase_Sky(HorizonHeight, Scale, datagetter, PieceType, VerticalOriginShiftMin, VerticalOriginShiftMax);
			ElementsInThisLayer = new List<WorldPieceBase>();
			ElementsInThisLayer.Add(item);
			break;
		}
		case WorldLayerBehaviourType.Ground_NoDistanceTiled:
		{
			WorldPiece_Tiled worldPiece_Tiled = new WorldPiece_Tiled(HorizonHeight, Scale, data_Getter, PieceType);
			float NextSpawnPoint = Sengine.WorldOriginandScale.X;
			worldPiece_Tiled.SetUpNewPiece(data_Getter, ref NextSpawnPoint, GetDepth(), PieceType, MinGap, MaxGap, HorizonHeight, VerticalOriginShiftMin, VerticalOriginShiftMax);
			worldPiece_Tiled.DrawOrigin.X = 0f;
			worldPiece_Tiled.vLocation.X = Sengine.WorldOriginandScale.X;
			ElementsInThisLayer = new List<WorldPieceBase>();
			ElementsInThisLayer.Add(worldPiece_Tiled);
			break;
		}
		}
	}

	public void UpdateLayerManager(float DeltaTime)
	{
		if (Active)
		{
			if (worldayertype == WorldLayerBehaviourType.NoDistanceDraw || worldayertype == WorldLayerBehaviourType.DistanceDraw)
			{
				UpdatePieceSpawner(DeltaTime);
			}
			else if (worldayertype == WorldLayerBehaviourType.Ground_NoDistanceTiled)
			{
				ElementsInThisLayer[0].UpdateWorldPieceBase(DeltaTime);
			}
			else if (worldayertype == WorldLayerBehaviourType.Sky_rearstretch)
			{
				ElementsInThisLayer[0].UpdateWorldPieceBase(DeltaTime);
			}
		}
	}

	private float GetDepth()
	{
		float num = Game1.Rnd.Next((int)(DepthMin * 100f), (int)(DepthMax * 100f));
		return num * 0.01f;
	}

	private void UpdatePieceSpawner(float DeltaTime)
	{
		if (Sengine.WorldOriginandScale.X > NextSpawnPoint)
		{
			float depth = GetDepth();
			bool flag = false;
			for (int i = 0; i < ElementsInThisLayer.Count; i++)
			{
				if (!flag && ElementsInThisLayer[i].SetUpNewPiece(data_Getter, ref NextSpawnPoint, depth, PieceType, MinGap, MaxGap, HorizonHeight, VerticalOriginShiftMin, VerticalOriginShiftMax))
				{
					flag = true;
					zdepthdrawsorter.AddNewEntryToList(i, ElementsInThisLayer.Cast<GameObject>().ToList());
					if (Sengine.WorldOriginandScale.X > NextSpawnPoint)
					{
						flag = false;
					}
				}
			}
		}
		for (int num = zdepthdrawsorter.DrawOrder.Count - 1; num > -1; num--)
		{
			if (ElementsInThisLayer[zdepthdrawsorter.DrawOrder[num]].UpdateWorldPieceBase(DeltaTime))
			{
				zdepthdrawsorter.RemoveEntryFromListByZDepthListIndex(num);
			}
		}
	}

	public void DrawLayerManager(SpriteBatch pointspritebatch)
	{
		if (worldayertype == WorldLayerBehaviourType.NoDistanceDraw || worldayertype == WorldLayerBehaviourType.DistanceDraw)
		{
			for (int i = 0; i < zdepthdrawsorter.DrawOrder.Count; i++)
			{
				ElementsInThisLayer[zdepthdrawsorter.DrawOrder[i]].DrawWorldPieceBase(pointspritebatch);
			}
		}
		else if (worldayertype == WorldLayerBehaviourType.Sky_rearstretch || worldayertype == WorldLayerBehaviourType.Ground_NoDistanceTiled)
		{
			ElementsInThisLayer[0].DrawWorldPieceBase(pointspritebatch);
		}
	}
}
