using System;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.IntroCutScene.ShotThree;

namespace TinyNiceVikings.IntroCutScene;

internal class ShotThreeManager
{
	private ShotHandler shothandler;

	private Erikkk eric;

	private MoonS3 moon;

	private SeaS3 sea;

	private SkyS3 sky;

	private StarsS3 stars;

	private float XPosition;

	private SingleShot singleshot;

	public ShotThreeManager()
	{
		shothandler = new ShotHandler(CurrentShot.Three);
		sky = new SkyS3();
		moon = new MoonS3();
		eric = new Erikkk();
		stars = new StarsS3();
		sea = new SeaS3();
		XPosition = 0f;
		singleshot = new SingleShot();
	}

	public bool UpdateShotThreeManager(Player player, out bool StartedExit, float DeltaTime, bool FadeIsActive)
	{
		if (XPosition < 1f)
		{
			float num = 0.2f;
			if (XPosition > 0.6f)
			{
				XPosition += Math.Min((XPosition - 0.6f) * 0.5f, DeltaTime * num);
			}
			else
			{
				XPosition += DeltaTime * num;
			}
		}
		else
		{
			XPosition = 1f;
		}
		eric.UpdateErikkk();
		sky.UpdateSkyS3();
		moon.UpdateMoonS3();
		stars.UpdateStarsS3();
		sea.UpdateSeaS3();
		return shothandler.UpdateShotHandler(player, IsLastShot: true, out StartedExit, FadeIsActive, DeltaTime);
	}

	public void DrawShotThreeManager(SpriteBatch pointspritebatch)
	{
		singleshot.DrawSingleShot(pointspritebatch);
		shothandler.DrawShotHandler(pointspritebatch);
	}
}
