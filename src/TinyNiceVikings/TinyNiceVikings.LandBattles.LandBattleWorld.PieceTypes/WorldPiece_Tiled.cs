using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;

namespace TinyNiceVikings.LandBattles.LandBattleWorld.PieceTypes;

internal class WorldPiece_Tiled : WorldPieceBase
{
	public WorldPiece_Tiled(float _HorizonHeight, float _Scale, LayerGetterBase datagetter, int PieceClass)
		: base(_Scale)
	{
	}

	public override void DrawWorldPieceBase(SpriteBatch pointspritebatch)
	{
		WorldOffsetTileDrawObject(pointspritebatch, SpriteSheetToDrawWith);
	}
}
