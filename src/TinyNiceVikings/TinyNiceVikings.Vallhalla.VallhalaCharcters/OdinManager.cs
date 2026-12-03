using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters;

internal class OdinManager
{
	private TeleportManager teleportmanager;

	public Odin odin;

	public OdinManager()
	{
		teleportmanager = new TeleportManager();
		odin = new Odin(teleportmanager.teleportsparkle.vLocation);
	}

	public void UpdaterOdinManager(ref float DeltaTime, out bool StartLerpToTown, VallhallaTrophy vallhallaTrophy, Player player)
	{
		StartLerpToTown = false;
		if (odin.SpeedUp)
		{
			DeltaTime *= 2f;
		}
		teleportmanager.UpdateTeleportManager(ref StartLerpToTown, ref DeltaTime, out var HideMiniOdin);
		odin.UpdateOdin(HideMiniOdin, DeltaTime, vallhallaTrophy, player);
	}

	public void TeleportAway()
	{
		odin.TeleportAway();
	}

	public void DrawOdinManager(SpriteBatch pointspritebatch)
	{
		odin.DrawOdin(pointspritebatch);
		teleportmanager.DrawTeleportManager(pointspritebatch);
	}
}
