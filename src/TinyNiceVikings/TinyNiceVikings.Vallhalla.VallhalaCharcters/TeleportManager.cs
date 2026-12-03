using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters;

internal class TeleportManager
{
	public TeleportSparkle teleportsparkle;

	private float Timer;

	public TeleportManager()
	{
		teleportsparkle = new TeleportSparkle(3f);
		teleportsparkle.vLocation = new Vector2(160f, 0f - (200f + 578f * Sengine.ScreenRatioUpwardsMultiplier.Y));
	}

	public void UpdateTeleportManager(ref bool StartLerpToTown, ref float DeltaTime, out bool HideMiniOdin)
	{
		DeltaTime *= 1.7f;
		HideMiniOdin = false;
		Timer += DeltaTime;
		if (Timer > 0.5f)
		{
			if (teleportsparkle.UpdateTeleportSparkle(DeltaTime))
			{
				StartLerpToTown = true;
			}
			if (teleportsparkle.SparkleChangedDirection)
			{
				HideMiniOdin = true;
			}
		}
	}

	public void DrawTeleportManager(SpriteBatch pointspritebatch)
	{
		teleportsparkle.DrawTeleportSparkle(pointspritebatch);
	}
}
