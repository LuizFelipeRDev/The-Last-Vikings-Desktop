using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.IntroCutScene;

internal class ShotOne : GameObject
{
	private ShotHandler shothandler;

	private int LoadCounter;

	public ShotOne()
	{
		shothandler = new ShotHandler(CurrentShot.One);
		DrawRect = new Rectangle(512, 700, 512, 230);
		scale = 2f;
		SetDrawOriginToCentre();
		vLocation = Sengine.ReferenceScreenRes * 0.5f;
	}

	public bool UpdateShotOne(Player player, out bool StartedExit, bool FadeIsActive, out bool LoadNow, float DeltaTime)
	{
		LoadNow = false;
		bool result = shothandler.UpdateShotHandler(player, IsLastShot: true, out StartedExit, FadeIsActive, DeltaTime);
		if (Game1.screenfade.fAlpha == 0f)
		{
			LoadCounter++;
			if (LoadCounter == 2)
			{
				LoadNow = true;
			}
		}
		return result;
	}

	public void DrawShotOne(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.vikingCutscene, Vector2.Zero, scale * Sengine.UltraWideSreenDownardsMultiplier, fAlpha);
		shothandler.DrawShotHandler(pointspritebatch);
	}
}
