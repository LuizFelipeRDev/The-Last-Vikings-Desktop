using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.HeroInfo.HeroSpecials;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.AttackFullscreenBlackOut;

internal class BlackOutManager
{
	private BlackOut blackout;

	private bool Deactivating;

	private bool ThisIsActive;

	private SuperScroller superscroller;

	public BlackOutManager()
	{
		blackout = new BlackOut();
		Deactivating = false;
		superscroller = new SuperScroller();
	}

	public void StartNewAttackType(HEROSKILL heroskill)
	{
		Deactivating = false;
		ThisIsActive = true;
		Vector3 LineColour = Vector3.Zero;
		Vector3 FrontLineColour = Vector3.Zero;
		Vector3 colourForBlackOut = landBattlePowerUpData.GetColourForBlackOut(heroskill, ref LineColour, ref FrontLineColour);
		blackout.ActivateNewBlackOut(colourForBlackOut);
		superscroller.Activate(LineColour, FrontLineColour);
	}

	public void Deactivate()
	{
		if (!Deactivating)
		{
			Deactivating = true;
			blackout.Deactivate();
			superscroller.Deactivate();
		}
	}

	public void UpdateBlackOutManager(float DeltaTime, ref bool IsActive)
	{
		if (ThisIsActive)
		{
			if (!IsActive)
			{
				Deactivate();
			}
			blackout.UpdateBlackOut(DeltaTime, ref IsActive);
			superscroller.UpdateSuperScroller(DeltaTime);
			if (Deactivating && blackout.fAlpha == 0f)
			{
				IsActive = false;
				ThisIsActive = false;
			}
		}
	}

	public void DrawBlackOutManager(SpriteBatch pointspritebatch)
	{
		blackout.DrawBlackOut(pointspritebatch);
		superscroller.DrawSuperScroller(pointspritebatch);
	}
}
