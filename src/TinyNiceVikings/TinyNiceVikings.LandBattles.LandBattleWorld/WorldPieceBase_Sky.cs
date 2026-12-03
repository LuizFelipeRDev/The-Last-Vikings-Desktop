using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;

namespace TinyNiceVikings.LandBattles.LandBattleWorld;

internal class WorldPieceBase_Sky : WorldPieceBase
{
	private Vector2 VScale;

	private float HorizonHeight;

	private int VerticalOriginShiftMin_Copy;

	private int VerticalOriginShiftMax_Copy;

	public WorldPieceBase_Sky(float _HorizonHeight, float _Scale, LayerGetterBase datagetter, int PieceClass, int _VerticalOriginShiftMin, int _VerticalOriginShiftMax)
		: base(_Scale)
	{
		int MinGap = 0;
		int MaxInt = 0;
		int num = 0;
		VerticalOriginShiftMin_Copy = _VerticalOriginShiftMin;
		VerticalOriginShiftMax_Copy = _VerticalOriginShiftMax;
		DrawRect = datagetter.GetLayerItem(PieceClass, ref SpriteSheetToDrawWith, ref DrawOrigin, ref MinGap, ref MaxInt, VerticalOriginShiftMin_Copy, VerticalOriginShiftMax_Copy);
		HorizonHeight = _HorizonHeight;
		VScale = new Vector2(1024 / DrawRect.Width, scale);
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
	}

	public override bool UpdateWorldPieceBase(float DeltaTime)
	{
		vLocation = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(new Vector2(0f, HorizonHeight), 0.1f, XOnly: true);
		vLocation.X = 512f;
		return base.UpdateWorldPieceBase(DeltaTime);
	}

	public override void DrawWorldPieceBase(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, SpriteSheetToDrawWith, Vector2.Zero, VScale);
	}
}
