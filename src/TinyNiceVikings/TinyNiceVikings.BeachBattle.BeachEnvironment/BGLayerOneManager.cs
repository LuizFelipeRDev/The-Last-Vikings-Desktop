using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.BeachBattle.BeachEnvironment;

internal class BGLayerOneManager
{
	public List<BeachBGLayerOnePiece> layeronepieces;

	public BGLayerOneManager(TownName townname)
	{
		layeronepieces = new List<BeachBGLayerOnePiece>();
		int numberOfItemsForLayerOne = BeachBGLayerOneData.GetNumberOfItemsForLayerOne(townname);
		for (int i = 0; i < numberOfItemsForLayerOne; i++)
		{
			BeachBGLayerOnePiece item = new BeachBGLayerOnePiece(townname);
			layeronepieces.Add(item);
		}
	}

	public BGLayerOneManager()
	{
		layeronepieces = new List<BeachBGLayerOnePiece>();
	}

	public void UpdateBGLayerOneManager(float DeltaTime)
	{
	}

	public void DrawBGLayerOneManager(SpriteBatch pointspritebatch)
	{
		foreach (BeachBGLayerOnePiece layeronepiece in layeronepieces)
		{
			layeronepiece.DrawLayerPiece(pointspritebatch);
		}
	}
}
