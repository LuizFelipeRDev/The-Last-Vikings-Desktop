using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Vallhalla.VallhalaCharcters.OdinText;
using TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters;

internal class VallhllaCharacterManager
{
	private ValkyrieManager valkyriemanager;

	private HeroGuy heroguy;

	private OdinManager odinmanager;

	private VallhallaTrophy vallhallaTrophy;

	private OdinTextManager odiantextmanager;

	public bool AllowExit;

	private bool SwitchedStateToVideoView;

	private bool ShowingVideoScreen;

	private float ExitAutoTimer;

	private bool Exited;

	public bool ForceExitNow;

	private bool SwitchedToFinal;

	private VideoCheatManager videochatmanager;

	public VallhllaCharacterManager(Player player, int RelicTaken, int HeroTaken, bool HeroWasKilled, int WaveRelicTakenFrom)
	{
		Exited = false;
		AllowExit = false;
		valkyriemanager = new ValkyrieManager();
		heroguy = new HeroGuy(player);
		odinmanager = new OdinManager();
		if (RelicTaken > -1)
		{
			vallhallaTrophy = new VallhallaTrophy(RelicTaken, player.trophy_andworldprogress.trophiesandprogress_FullWave[WaveRelicTakenFrom].relicstatuses[RelicTaken]);
		}
		else
		{
			vallhallaTrophy = new VallhallaTrophy(RelicTaken, null);
		}
		odiantextmanager = new OdinTextManager(RelicTaken, HeroTaken, HeroWasKilled);
		SwitchedStateToVideoView = false;
		SwitchedToFinal = false;
	}

	public void VideoIsComplete(Player player)
	{
		if (videochatmanager.VideoIsComplete(player))
		{
			heroguy.Revive();
		}
	}

	public void UpdtteVallhllaCharacterManager(float DeltaTime, Player player)
	{
		bool StartLerpToTown = false;
		odinmanager.UpdaterOdinManager(ref DeltaTime, out StartLerpToTown, vallhallaTrophy, player);
		if (odinmanager.odin.odinsbeam.TeleportAwayIsComplete && !SwitchedStateToVideoView)
		{
			if (odiantextmanager.HeroWasKiled)
			{
				SwitchedStateToVideoView = true;
				ShowingVideoScreen = true;
			}
			else
			{
				SwitchedToFinal = true;
				AllowExit = true;
			}
		}
		if (StartLerpToTown)
		{
			MenuCameraManager.TransirionCameraFromLogoToCampFire();
		}
		valkyriemanager.UpdateValkyrieManager(DeltaTime, StartLerpToTown, player);
		heroguy.UpdateHeroGuy(DeltaTime, valkyriemanager);
		vallhallaTrophy.UpdateVallhallaTrophy(DeltaTime, valkyriemanager);
		odiantextmanager.UpdateOdinTextManager(odinmanager.odin, player, valkyriemanager.ValkyriesHaveFlownOff, heroguy);
		if (odiantextmanager.TeleportAwayNow)
		{
			odinmanager.TeleportAway();
		}
		ForceExitNow = false;
		if (SwitchedStateToVideoView)
		{
			if (videochatmanager == null)
			{
				videochatmanager = new VideoCheatManager(player);
			}
			ForceExitNow = videochatmanager.UpdateVideoCheatManager(DeltaTime, player);
			if (ForceExitNow)
			{
				AllowExit = true;
			}
		}
		if (SwitchedToFinal && AllowExit && !Exited)
		{
			ExitAutoTimer -= DeltaTime;
			if (ExitAutoTimer < 0f)
			{
				ForceExitNow = true;
			}
		}
	}

	public void DrawVallhllaCharacterManager(SpriteBatch pointspritebatch)
	{
		valkyriemanager.DrawValkyrieManager(pointspritebatch);
		heroguy.DrawHeroGuy(pointspritebatch);
		odinmanager.DrawOdinManager(pointspritebatch);
		vallhallaTrophy.DrawVallhallaTrophy(pointspritebatch);
		if (SwitchedStateToVideoView)
		{
			videochatmanager.DrawVideoCheatManager(pointspritebatch);
		}
	}
}
