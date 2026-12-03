using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.Weather.Fog;
using TinyNiceVikings.Game.World.Weather.Snow;

namespace TinyNiceVikings.Game.World.Weather;

internal class WeatherManager
{
	private WEATHERTYPE weathertype;

	private FogManager fogmanager;

	private RainManager rainmanager;

	private SnowManager snowmanager;

	private DustCloudsManager dustcloudsmanager;

	private CNYConfettiManager cnyconfettimanager;

	public WeatherManager()
	{
		weathertype = WEATHERTYPE.None;
		fogmanager = new FogManager();
		rainmanager = new RainManager();
		snowmanager = new SnowManager();
		dustcloudsmanager = new DustCloudsManager();
		cnyconfettimanager = new CNYConfettiManager();
	}

	public void UpdateWeatherManager(float DeltaTime)
	{
		if (weathertype != WorldLayoutData.CurrentlyActiveWeatherType)
		{
			switch (weathertype)
			{
			case WEATHERTYPE.Fog:
				fogmanager.DeactivateFogManager();
				break;
			case WEATHERTYPE.Rain:
				rainmanager.DeactivateRain();
				break;
			case WEATHERTYPE.EV_Snow:
				snowmanager.DeactivateSnow();
				break;
			case WEATHERTYPE.EV_DustClouds:
				dustcloudsmanager.DeactivateDustClouds();
				break;
			case WEATHERTYPE.EV_CNYConfetti:
				cnyconfettimanager.DeactivateCNYConfetti();
				break;
			}
			weathertype = WorldLayoutData.CurrentlyActiveWeatherType;
			switch (weathertype)
			{
			case WEATHERTYPE.Fog:
				fogmanager.ActivateFogManager();
				break;
			case WEATHERTYPE.Rain:
				rainmanager.ActivateRain();
				break;
			case WEATHERTYPE.EV_Snow:
				snowmanager.ActivateSnow();
				break;
			case WEATHERTYPE.EV_DustClouds:
				dustcloudsmanager.ActivateDustClouds();
				break;
			case WEATHERTYPE.EV_CNYConfetti:
				cnyconfettimanager.ActivateCNYConfetti();
				break;
			}
		}
		rainmanager.UpdateRainManager(DeltaTime);
		fogmanager.UpdateFogManager(DeltaTime);
		snowmanager.UpdateSnowManager(DeltaTime);
		dustcloudsmanager.UpdateDustCloudsManager(DeltaTime);
		cnyconfettimanager.UpdateCNYConfettiManager(DeltaTime);
	}

	public void DrawWeatherManager(SpriteBatch pointspritebatch)
	{
		fogmanager.DraeFogManager(pointspritebatch);
		rainmanager.DrawRainManager(pointspritebatch);
		snowmanager.DrawSnowManager(pointspritebatch);
		dustcloudsmanager.DrawDustCloudsManager(pointspritebatch);
		cnyconfettimanager.DrawCNYConfettiManager(pointspritebatch);
	}
}
