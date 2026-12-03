using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.SpecialAttack.SpecialButton;

internal class ButtonRendererFrame : GameObject
{
	public ButtonRendererFrame()
	{
		scale = 1.5f;
		SetActive(IsActive: false);
		SetDrawOriginToCentre();
	}

	public void SetActive(bool IsActive)
	{
		if (IsActive)
		{
			DrawRect = new Rectangle(568, 260, 59, 59);
		}
		else
		{
			DrawRect = new Rectangle(628, 260, 59, 59);
		}
	}

	public void DrawButtonRendererFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
	}
}
