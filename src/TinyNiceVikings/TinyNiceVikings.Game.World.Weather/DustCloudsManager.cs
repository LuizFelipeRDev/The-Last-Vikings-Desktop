using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.World.Weather.DustClouds;

namespace TinyNiceVikings.Game.World.Weather;

internal class DustCloudsManager
{
	private bool IsActive;

	private DustCloudsEffect dustcloudeffect;

	public DustCloudsManager()
	{
		dustcloudeffect = new DustCloudsEffect();
	}

	public void ActivateDustClouds()
	{
		IsActive = true;
		dustcloudeffect.ActivateDustCloudsEffect();
	}

	public void DeactivateDustClouds()
	{
		dustcloudeffect.DeactivateDustCloudsEffect();
	}

	public void UpdateDustCloudsManager(float DeltaTime)
	{
		if (IsActive)
		{
			dustcloudeffect.UpdateDustCloudsEffect(DeltaTime);
			if (!dustcloudeffect.IsActive)
			{
				IsActive = false;
			}
		}
	}

	public void DrawDustCloudsManager(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			dustcloudeffect.DrawDustCloudsEffect(pointspritebatch);
		}
	}
}
