using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.Game.World;

internal class DistantLayerdObjectManager
{
	internal static void SetNewObjectAtDistance(GameObject newObjectToSetUp, ref float NextSpawnPoint, Rectangle DrawRectForThisPiece, float ZDepthForNewPiece, float SpawnGapMin, float SpawnGapMax, float HorizonHeight, bool UseMendedTilingMethod_ToGetOverWTFYouWroteBefore = false)
	{
		if (UseMendedTilingMethod_ToGetOverWTFYouWroteBefore)
		{
			float num = NextSpawnPoint;
			newObjectToSetUp.SetZDepth(ZDepthForNewPiece);
			NextSpawnPoint = num;
			newObjectToSetUp.DrawRect = DrawRectForThisPiece;
			newObjectToSetUp.bActive = true;
			float thisObjectWidthAsZDepth = RenderMath.GetThisObjectWidthAsZDepth((float)newObjectToSetUp.DrawRect.Width * newObjectToSetUp.scale, newObjectToSetUp.GetZDepth());
			NextSpawnPoint += thisObjectWidthAsZDepth;
			NextSpawnPoint += (float)Game1.Rnd.Next((int)(SpawnGapMin * newObjectToSetUp.scale * 100f), (int)(SpawnGapMax * newObjectToSetUp.scale * 100f)) * 0.001f;
			newObjectToSetUp.vLocation = new Vector2(num + thisObjectWidthAsZDepth + Sengine.ReferenceScreenRes.X * 0.5f * (1f / newObjectToSetUp.ZDepth_Inverted) / Sengine.WorldOriginandScale.Z, HorizonHeight);
		}
		else
		{
			newObjectToSetUp.SetZDepth(ZDepthForNewPiece);
			NextSpawnPoint = Sengine.WorldOriginandScale.X;
			newObjectToSetUp.DrawRect = DrawRectForThisPiece;
			newObjectToSetUp.DrawOrigin = new Vector2(newObjectToSetUp.DrawRect.Width, newObjectToSetUp.DrawRect.Height);
			newObjectToSetUp.bActive = true;
			float thisObjectWidthAsZDepth2 = RenderMath.GetThisObjectWidthAsZDepth((float)newObjectToSetUp.DrawRect.Width * newObjectToSetUp.scale, newObjectToSetUp.GetZDepth());
			NextSpawnPoint += Game1.Rnd.Next((int)(thisObjectWidthAsZDepth2 * SpawnGapMin), (int)(thisObjectWidthAsZDepth2 * SpawnGapMax));
			newObjectToSetUp.vLocation = new Vector2(Sengine.WorldOriginandScale.X + thisObjectWidthAsZDepth2 + Sengine.ReferenceScreenRes.X * 0.5f * (1f / newObjectToSetUp.ZDepth_Inverted) / Sengine.WorldOriginandScale.Z, WorldData.OceanHorizonHeight);
		}
	}

	internal static bool UpdateDistantLayerdObjectManagerGameObject(GameObject go)
	{
		bool result = false;
		if (RenderMath.TranslateWorldOffsetDistanceToScreenSpace(go, XOnly: true).X < 0f)
		{
			result = true;
			go.bActive = false;
		}
		return result;
	}
}
