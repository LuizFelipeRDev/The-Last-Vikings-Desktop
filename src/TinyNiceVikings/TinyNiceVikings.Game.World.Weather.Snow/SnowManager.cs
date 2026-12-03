using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.World.Weather.Snow;

internal class SnowManager
{
	private bool IsActive;

	private SnowEffect snoweffect;

	public SnowManager()
	{
		snoweffect = new SnowEffect();
	}

	public void ActivateSnow()
	{
		IsActive = true;
		snoweffect.ActivateSnowEffect();
	}

	public void DeactivateSnow()
	{
		snoweffect.DeactivateSnowEffect();
	}

	public void UpdateSnowManager(float DeltaTime)
	{
		if (IsActive)
		{
			snoweffect.UpdateSnowEffect(DeltaTime);
			if (!snoweffect.IsActive)
			{
				IsActive = false;
			}
		}
	}

	public void DrawSnowManager(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			snoweffect.DrawSnowEffect(pointspritebatch);
		}
	}
}
