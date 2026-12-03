using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using SEngine.Particles;

namespace TinyNiceVikings.LandBattles.XPDrop;

internal class XPBottle : GameObject
{
	private BounceController bouncer;

	private Vector2 StartLocation;

	private float Timer;

	private float WaitToStartTimer;

	private Character chatacterref;

	public void Reset()
	{
		bActive = false;
	}

	public void ActivateNewXPBottole(Character VikingHero, int XPEarned, bool AtCap, float WaitTime)
	{
		chatacterref = VikingHero;
		bActive = true;
		if (AtCap)
		{
			SetAllColours(0.5f, 0.5f, 0.5f);
			SetAlpha(AlphaTargetOnly: false, 0.1f, 0f, 0.5f);
		}
		else
		{
			SetAllColours(1f, 1f, 1f);
			SetAlpha(AlphaTargetOnly: false, 0.1f, 0f, 1f);
		}
		if (XPEarned <= 20)
		{
			DrawRect = new Rectangle(335, 13, 13, 13);
		}
		else if (XPEarned <= 50)
		{
			DrawRect = new Rectangle(335, 27, 13, 13);
		}
		else if (XPEarned <= 100)
		{
			DrawRect = new Rectangle(349, 18, 15, 15);
		}
		else
		{
			DrawRect = new Rectangle(365, 18, 17, 17);
		}
		SetDrawOriginToPoint(DrawOriginPosition.CentreBottom);
		scale = 3f;
		WaitToStartTimer = WaitTime;
	}

	public void UpdateXPBottle(float DeltaTime)
	{
		if (!bActive)
		{
			return;
		}
		if (WaitToStartTimer > 0f)
		{
			WaitToStartTimer -= DeltaTime;
			if (WaitToStartTimer <= 0f)
			{
				bouncer = new BounceController(chatacterref.vLocation - new Vector2(0f, 50f), MathStuff.getRandomFloat(-30f, 30f, Game1.Rnd), 0f, MathStuff.getRandomFloat(0.25f, 0.5f, Game1.Rnd), 0.5f, 0f - MathStuff.getRandomFloat(300f, 500f, Game1.Rnd), 900f);
			}
			return;
		}
		UpdateColours(DeltaTime);
		bouncer.UpdateBounceController_GetChangeFromLastFrame(DeltaTime);
		if (!bouncer.IsActive)
		{
			Timer += DeltaTime;
			if (Timer > 0.5f && fTargetAlpha != 0f)
			{
				SetAlpha(AlphaTargetOnly: true, 0.8f, 1f, 0f);
			}
		}
		if (Timer > 0.8f && fAlpha == 0f)
		{
			bActive = false;
		}
	}

	public void DrawXPBottle(SpriteBatch pointspritebatch)
	{
		if (bActive && !(WaitToStartTimer > 0f))
		{
			vLocation = bouncer.CurrentLoc;
			WorldOffsetDraw(pointspritebatch, AssetContainer.UISheet);
		}
	}
}
