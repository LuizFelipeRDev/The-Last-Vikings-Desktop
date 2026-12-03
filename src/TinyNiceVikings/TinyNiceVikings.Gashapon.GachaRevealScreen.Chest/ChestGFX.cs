using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Chest;

internal class ChestGFX : GameObject
{
	private PopLerper plerper;

	private float FullScale;

	private GameObject WhiteTop;

	private float Timer;

	private bool SaclingWhite;

	public ChestGFX(GachaPair gachapair)
	{
		DrawRect = ChestData.GetChectRectangle(gachapair);
		plerper = new PopLerper();
		FullScale = 6f;
		SetDrawOriginToCentre();
		bActive = true;
		WhiteTop = new GameObject();
		WhiteTop.DrawRect = ChestData.GetChectRectangle(gachapair, IsWhite: true);
		WhiteTop.SetAlpha(0f);
		WhiteTop.scale = FullScale;
		WhiteTop.DrawOrigin = DrawOrigin;
		SaclingWhite = false;
	}

	public bool UpdateChestGFX(float DeltaTime)
	{
		bool result = false;
		POPLERPER_STATUS pOPLERPER_STATUS = plerper.OnUpdate(DeltaTime);
		scale = plerper.CurrentValue * FullScale;
		if (pOPLERPER_STATUS == POPLERPER_STATUS.COMPLETED && !WhiteTop.bActive)
		{
			Timer += DeltaTime;
			if (Timer > 0.7f)
			{
				WhiteTop.bActive = true;
				WhiteTop.SetAlpha(AlphaTargetOnly: false, 0.2f, 0f, 1f);
			}
		}
		if (WhiteTop.bActive)
		{
			WhiteTop.UpdateColours(DeltaTime);
			if (WhiteTop.fAlpha == 1f && bActive)
			{
				result = true;
				SaclingWhite = true;
				bActive = false;
				WhiteTop.SetAlpha(AlphaTargetOnly: true, 0.5f, 0f, 0f);
				SaclingWhite = true;
			}
		}
		if (SaclingWhite)
		{
			WhiteTop.scale += 60f * DeltaTime;
		}
		return result;
	}

	public void DrawChestGFX(SpriteBatch pointspritebatch, Vector2 Possition)
	{
		if (bActive)
		{
			Draw(pointspritebatch, AssetContainer.SpriteSheet, Possition);
		}
		if (WhiteTop.bActive)
		{
			WhiteTop.Draw(pointspritebatch, AssetContainer.SpriteSheet, Possition);
		}
	}
}
