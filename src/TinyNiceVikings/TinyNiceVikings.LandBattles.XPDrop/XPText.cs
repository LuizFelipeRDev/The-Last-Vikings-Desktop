using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.LandBattles.XPDrop;

internal class XPText : GameObject
{
	private float ExTimer;

	private Vector2 Location;

	private string TextToDraw;

	private Character pixelch_ref;

	private float Speed;

	private float Dir;

	private float DirMult;

	private float StartPauseTimer;

	public void Reset()
	{
		bActive = false;
	}

	public void ActivatXP(int XP, Character Guy, bool AtCap, float PauseTime)
	{
		StartPauseTimer = PauseTime;
		SetAlpha(AlphaTargetOnly: false, 0.1f, 0f, 1f);
		ExTimer = 0f;
		bActive = true;
		pixelch_ref = Guy;
		TextToDraw = "XP+" + XP;
		SetAllColours(ColourData.MainGreen);
		if (AtCap)
		{
			TextToDraw = "MAX";
			SetAllColours(ColourData.MainOrange);
		}
		vLocation = Vector2.Zero;
		Speed = MathStuff.getRandomFloat(18f, 30f, Game1.Rnd);
		Dir = MathStuff.getRandomFloat(-10f, 10f, Game1.Rnd);
		DirMult = 1f;
	}

	public void UpdateXPText(float DeltaTime)
	{
		if (!bActive)
		{
			return;
		}
		if (StartPauseTimer > 0f)
		{
			StartPauseTimer -= DeltaTime;
			return;
		}
		ExTimer += DeltaTime;
		vLocation.Y -= Speed * DeltaTime;
		if (DirMult > 0f)
		{
			vLocation.X += Dir * DeltaTime * DirMult;
			DirMult -= DeltaTime * 0.5f;
			if (DirMult < 0f)
			{
				DirMult = 0f;
			}
		}
		Speed -= DeltaTime * 5f;
		if (Speed < 0f)
		{
			Speed = 0f;
		}
		if (ExTimer > 1.5f && fTargetAlpha != 0f)
		{
			SetAlpha(AlphaTargetOnly: true, 1f, 1f, 0f);
		}
		UpdateColours(DeltaTime);
		Location = RenderMath.TranslateWorldSpaceToScreenSpace(pixelch_ref.vLocation);
		Location.Y -= 64f * Sengine.WorldOriginandScale.Z;
		if (fAlpha == 0f && ExTimer > 0.4f)
		{
			bActive = false;
		}
	}

	public void DrawXPText(SpriteBatch pointspritebatch)
	{
		if (bActive && !(StartPauseTimer > 0f))
		{
			TextFunctions.DrawJustifiedText(TextToDraw, AssetContainer.TextScaleFour, Location + vLocation, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		}
	}
}
