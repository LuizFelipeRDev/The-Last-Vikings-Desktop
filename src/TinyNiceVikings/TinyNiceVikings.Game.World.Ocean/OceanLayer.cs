using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.World.Ocean;

internal class OceanLayer
{
	private OceanPiece oceanpiece;

	public OceanLayer(int LayerIndex, ref float YPos, int TotalLayers)
	{
		oceanpiece = new OceanPiece(LayerIndex, TotalLayers, ref YPos);
	}

	public void UpdateOceanLayer(float DeltaTime)
	{
		oceanpiece.UpdateOceanPiece(DeltaTime);
	}

	public void DrawOceanLayer(SpriteBatch pointspritebatch)
	{
		oceanpiece.DrawOceanPiece(pointspritebatch);
	}

	public void SetUpForNewWave()
	{
	}

	public void DoNewWaveNow()
	{
	}
}
