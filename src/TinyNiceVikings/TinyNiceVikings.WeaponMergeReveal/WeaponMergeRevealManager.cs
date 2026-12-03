using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.Audio;
using TinyNiceVikings.WeaponMergeReveal.MergeText;

namespace TinyNiceVikings.WeaponMergeReveal;

internal class WeaponMergeRevealManager
{
	internal static int WeaponIndexForReveal;

	internal static bool WeaponMergeWasSuccess;

	private MergeWorldManager mergeworldmanager;

	private MergeTextManager mergetextmanager;

	internal static Vector3 WorldPosition;

	internal static bool ResetCameraFromSHowingWeaponMergeNow;

	private float Timer;

	public WeaponMergeRevealManager(Player player)
	{
		MusicManager.playsong(SongTitle.Forge, ref Game1.MusicMngr, restart: true);
		Timer = 0f;
		Game1.gamestate = GameState.MergeResultReveal;
		ResetCameraFromSHowingWeaponMergeNow = true;
		mergeworldmanager = new MergeWorldManager();
		mergetextmanager = new MergeTextManager(player);
		WorldPosition = Sengine.WorldOriginandScale;
		CameraManager.HardSetCameraPosition(new Vector3(0f, WorldPosition.Y, WorldPosition.Z));
		player.SaveThisPlayer();
	}

	public void UpdateWeaponMergeManager(Player player, float DeltaTime)
	{
		mergeworldmanager.UpdateMergeWorldManager(DeltaTime);
		mergetextmanager.UpdateMergeTextManager(player, DeltaTime);
		Timer += DeltaTime;
		if (!Game1.screenfade.bActive && Timer > 1f && (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped))
		{
			player.inputmap.ConsumBackButton();
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.Menu;
		}
	}

	public void DrawWeaponMergeManager(SpriteBatch pointspritebatch)
	{
		mergeworldmanager.DrawMergeWorldManager(pointspritebatch);
		mergetextmanager.DrawMergeTextManager(pointspritebatch);
	}
}
