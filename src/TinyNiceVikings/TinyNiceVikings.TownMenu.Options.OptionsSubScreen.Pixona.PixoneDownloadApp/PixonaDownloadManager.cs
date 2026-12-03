using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixoneDownloadApp;

internal class PixonaDownloadManager
{
	private UITiledFramebox uitiledbox;

	private Vector2 ExtraOffset;

	public PixonaDownloadManager()
	{
		uitiledbox = new UITiledFramebox(10, 5, SceneData.PixelScale);
		ExtraOffset = Sengine.ReferenceScreenRes * 0.5f;
	}

	public void UpdatePixonaDownloadManager(float DeltaTime, Vector2 Offset)
	{
	}

	public void DrawPixonaDownloadManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		uitiledbox.DrawFramebox(pointspritebatch, Offset + ExtraOffset);
	}
}
