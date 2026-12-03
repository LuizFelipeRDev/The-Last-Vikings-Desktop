using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.Keyboard;

internal class Key : GameObject
{
	private GameObject HighlightKey;

	public int ButtonIndex;

	public Key(int _ButtonIndex)
	{
		scale = 3f;
		ButtonIndex = _ButtonIndex;
		DrawRect = new Rectangle(260, 283, 27, 27);
		DrawRect.X += 28 * ButtonIndex;
		float num = scale * 28f;
		vLocation.X = num * (float)ButtonIndex;
		vLocation.X -= num * 5f;
		vLocation.X += 512f;
		SetDrawOriginToCentre();
		HighlightKey = new GameObject();
		HighlightKey.scale = scale;
		HighlightKey.DrawRect = DrawRect;
		HighlightKey.DrawRect.Y += 28;
		HighlightKey.SetAlpha(0f);
		HighlightKey.SetDrawOriginToCentre();
	}

	public bool UpdateKey(Vector2 Offset, Player player, float DeltaTime, bool CanPress, bool StringAtMaxLength)
	{
		bool flag = false;
		if (CanPress)
		{
			if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
			{
				flag = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Offset, scale, DrawRect.Width, DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]);
			}
			if (flag)
			{
				if (StringAtMaxLength)
				{
					HighlightKey.SetAllColours(1f, 0.5f, 0.5f);
				}
				else
				{
					HighlightKey.SetAllColours(1f, 1f, 1f);
				}
				HighlightKey.SetAlpha(AlphaTargetOnly: false, 0.3f, 1f, 0f);
			}
		}
		HighlightKey.UpdateColours(DeltaTime);
		return flag;
	}

	public void DrawKey(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
		if (HighlightKey.fAlpha > 0f)
		{
			HighlightKey.Draw(pointspritebatch, AssetContainer.UISheetThree, vLocation + Offset);
		}
	}
}
