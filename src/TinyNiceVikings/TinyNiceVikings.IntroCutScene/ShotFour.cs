using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.IntroCutScene;

internal class ShotFour : GameObject
{
	private ShotHandler shothandler;

	public ShotFour()
	{
		shothandler = new ShotHandler(CurrentShot.Four);
		DrawRect = new Rectangle(0, 0, 512, 230);
		scale = 2f;
		SetDrawOriginToCentre();
		vLocation = Sengine.ReferenceScreenRes * 0.5f;
	}

	public bool UpdateShotFour(Player player, out bool StartedExit, bool FadeIsActive, float DeltaTime)
	{
		return shothandler.UpdateShotHandler(player, IsLastShot: true, out StartedExit, FadeIsActive, DeltaTime);
	}

	public void DrawShotFour(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.vikingCutscene, Vector2.Zero, scale * Sengine.UltraWideSreenDownardsMultiplier, fAlpha);
		shothandler.DrawShotHandler(pointspritebatch);
	}
}
