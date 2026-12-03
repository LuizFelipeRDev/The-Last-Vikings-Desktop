using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.World;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;

namespace TinyNiceVikings.LandBattles.LandBattleWorld;

internal class WorldPieceBase : GameObject
{
	public Texture2D SpriteSheetToDrawWith;

	private bool Active;

	private int MaxGap;

	public WorldPieceBase(float _Scale)
	{
		Active = false;
		scale = _Scale;
	}

	public bool SetUpNewPiece(LayerGetterBase datagetter, ref float NextSpawnPoint, float NewDepth, int PieceClass, int MinGap, int MaxGap, float HorizonHeight, int MinVerticalOffset, int MaxVerticalOffset)
	{
		bool result = false;
		if (!Active)
		{
			Active = true;
			result = true;
			Rectangle layerItem = datagetter.GetLayerItem(PieceClass, ref SpriteSheetToDrawWith, ref DrawOrigin, ref MinGap, ref MaxGap, MinVerticalOffset, MaxVerticalOffset);
			DistantLayerdObjectManager.SetNewObjectAtDistance(this, ref NextSpawnPoint, layerItem, NewDepth, MinGap, MaxGap, HorizonHeight, UseMendedTilingMethod_ToGetOverWTFYouWroteBefore: true);
			return result;
		}
		return result;
	}

	public virtual bool UpdateWorldPieceBase(float DeltaTime)
	{
		bool flag = false;
		if (Active)
		{
			flag = DistantLayerdObjectManager.UpdateDistantLayerdObjectManagerGameObject(this);
			if (flag)
			{
				Active = false;
			}
		}
		return flag;
	}

	public virtual void DrawWorldPieceBase(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, SpriteSheetToDrawWith, CheckCull: true, UseZDepthForScale: false, XOnly: true);
	}
}
