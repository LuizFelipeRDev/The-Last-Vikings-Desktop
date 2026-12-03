using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Adverrtising.TunelWorld;

internal class TunnelOfTimeBG : GameObject
{
	public TunnelOfTimeBG()
	{
		DrawRect = TunnelData.GetBackground();
		scale = SceneData.PixelScale;
		DrawOrigin = new Vector2(0f, DrawRect.Height);
		vLocation.Y = Sengine.ReferenceScreenRes.Y;
	}

	public void DrawTunnelOfTimeBG(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheet);
	}
}
