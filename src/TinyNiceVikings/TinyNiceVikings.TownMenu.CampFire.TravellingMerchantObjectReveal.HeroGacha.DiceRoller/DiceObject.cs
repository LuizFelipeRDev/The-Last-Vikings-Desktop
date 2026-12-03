using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.DiceRoller;

internal class DiceObject : GameObject
{
	private bool _IsPermanent;

	private float HoldTime;

	private Vector2 ExtraPos;

	public DiceObject()
	{
		bActive = false;
	}

	public void Activate(int DiceRollValue, bool IsPermanent)
	{
		DrawRect = DiceData.GetRectangle(DiceRollValue);
		_IsPermanent = IsPermanent;
		bActive = true;
		ExtraPos = new Vector2(Game1.Rnd.Next(-20, 20), Game1.Rnd.Next(-20, 20));
		ExtraPos *= 0.3f;
		ExtraPos = Vector2.Zero;
		HoldTime = 0.06f;
		SetAlpha(AlphaTargetOnly: false, 0.2f, 1f, 0f);
		SetDrawOriginToCentre();
	}

	public void UpdateDiceObject(float DeltaTime)
	{
		if (bActive)
		{
			if (HoldTime > 0f)
			{
				HoldTime -= DeltaTime;
			}
			if (HoldTime <= 0f)
			{
				UpdateColours(DeltaTime);
			}
			if (fAlpha == 0f)
			{
				bActive = false;
			}
		}
	}

	public void DrawDiceObject(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (bActive)
		{
			Draw(pointspritebatch, AssetContainer.UISheetThree, Offset + ExtraPos);
		}
	}
}
