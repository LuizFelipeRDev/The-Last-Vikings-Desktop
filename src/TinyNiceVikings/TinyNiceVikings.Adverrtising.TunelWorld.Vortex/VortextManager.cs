using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Adverrtising.TunelWorld.Vortex;

internal class VortextManager
{
	private CoreSystem coresystem;

	private Vector2 Position;

	private RingManager ringmaster;

	public VortextManager(Vector2 Location)
	{
		coresystem = new CoreSystem();
		Position = Location;
		ringmaster = new RingManager();
	}

	public void UpdateVortextManager(float DeltaTime)
	{
		coresystem.UpdateCoreSystem(DeltaTime);
		ringmaster.UpdateRingManager(DeltaTime);
	}

	public void DrawVortextManager(SpriteBatch pointspritebatch)
	{
		ringmaster.DrawRingManager(pointspritebatch, Position);
		coresystem.DrawCoreSystem(pointspritebatch, Position);
	}
}
