using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.TitleScreen;

internal class LogoMananger
{
	private Logo logo;

	private LerpHandler_Float lerper;

	public LogoMananger()
	{
		logo = new Logo();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -256f, 0f, 3f);
	}

	public void UpdateLogoMananger(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
	}

	public void DrawLogoManager(SpriteBatch pointspritebatch)
	{
		if (Sengine.WorldOriginandScale.Y < -400f)
		{
			logo.DrawLogo(pointspritebatch, new Vector2(0f, lerper.Value));
		}
	}
}
