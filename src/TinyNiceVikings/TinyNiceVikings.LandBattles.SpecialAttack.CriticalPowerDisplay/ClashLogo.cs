using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;

namespace TinyNiceVikings.LandBattles.SpecialAttack.CriticalPowerDisplay;

internal class ClashLogo : GameObject
{
	private PopLerper poplerp;

	private float TgtScale;

	public void ActivateClashLogo(bool IsEpic)
	{
		poplerp = new PopLerper();
		if (IsEpic)
		{
			vLocation = new Vector2(0f, 0f);
			TgtScale = 6f;
			DrawRect = new Rectangle(294, 427, 48, 12);
			SetAlpha(0.8f);
			SetAllColours(1f, 1f, 1f);
		}
		else
		{
			vLocation = new Vector2(0f, 0f);
			DrawRect = new Rectangle(294, 440, 50, 12);
			TgtScale = 4f;
			SetAlpha(0.8f);
		}
		SetDrawOriginToCentre();
	}

	public void UpateClashLogo(float DeltaTime)
	{
		poplerp.OnUpdate(DeltaTime);
		scale = TgtScale * poplerp.CurrentValue;
	}

	public void DrawClashLogo(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
	}
}
