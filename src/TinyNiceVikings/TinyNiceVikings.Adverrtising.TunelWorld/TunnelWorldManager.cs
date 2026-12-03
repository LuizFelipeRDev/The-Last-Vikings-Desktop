using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Adverrtising.TunelWorld.Vortex;

namespace TinyNiceVikings.Adverrtising.TunelWorld;

internal class TunnelWorldManager
{
	private TunnelOfTimeBG tunneloftime;

	private VortextManager vortexmanager;

	public TunnelWorldManager()
	{
		tunneloftime = new TunnelOfTimeBG();
		vortexmanager = new VortextManager(new Vector2(512f, 350f));
	}

	public void UpdateTunnelWorldManager(float DeltaTime)
	{
		vortexmanager.UpdateVortextManager(DeltaTime);
	}

	public void DarwTunnelWorldManager(SpriteBatch pointspritebatch)
	{
		tunneloftime.DrawTunnelOfTimeBG(pointspritebatch);
		vortexmanager.DrawVortextManager(pointspritebatch);
	}
}
