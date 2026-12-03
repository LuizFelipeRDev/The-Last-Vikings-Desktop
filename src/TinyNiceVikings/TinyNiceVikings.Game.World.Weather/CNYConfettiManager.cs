using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.World.Weather.CNYConfetti;

namespace TinyNiceVikings.Game.World.Weather;

internal class CNYConfettiManager
{
	private bool IsActive;

	private CNYConfettiEffect cnyconfettieffect;

	public CNYConfettiManager()
	{
		cnyconfettieffect = new CNYConfettiEffect();
	}

	public void ActivateCNYConfetti()
	{
		IsActive = true;
		cnyconfettieffect.ActivateCNYConfettiEffect();
	}

	public void DeactivateCNYConfetti()
	{
		cnyconfettieffect.DeactivateCNYConfettiEffect();
	}

	public void UpdateCNYConfettiManager(float DeltaTime)
	{
		if (IsActive)
		{
			cnyconfettieffect.UpdateCNYConfettiEffect(DeltaTime);
			if (!cnyconfettieffect.IsActive)
			{
				IsActive = false;
			}
		}
	}

	public void DrawCNYConfettiManager(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			cnyconfettieffect.DrawCNYConfettiEffect(pointspritebatch);
		}
	}
}
