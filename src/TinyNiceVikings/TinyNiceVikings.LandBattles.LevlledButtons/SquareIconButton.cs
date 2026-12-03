using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.LevlledButtons;

internal class SquareIconButton : GameObject
{
	private GameObject WhiteFlasherl;

	public SquareIconButton(float _Scale, LevellButtonType levelbuttontype)
	{
		scale = _Scale;
		DrawRect = LevelButtonData.GetLevelButtonRectangle(levelbuttontype);
		SetDrawOriginToCentre();
		WhiteFlasherl = new GameObject();
		WhiteFlasherl.DrawRect = Game1.WHitePixelRect;
		WhiteFlasherl.scale = scale * (float)(DrawRect.Width - 4);
		WhiteFlasherl.SetDrawOriginToCentre();
		WhiteFlasherl.SetAlpha(0f);
	}

	public void DoFlash()
	{
		WhiteFlasherl.SetAlpha(AlphaTargetOnly: false, 0.6f, 1f, 0f);
	}

	public void UpdateSquareIconButton(float DeltaTime)
	{
		WhiteFlasherl.UpdateColours(DeltaTime);
	}

	public void DrawSquareIconButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
		WhiteFlasherl.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset);
	}
}
