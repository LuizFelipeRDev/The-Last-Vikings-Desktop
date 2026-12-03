using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.MapViewer;
using TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView;

internal class HeroXPViewManager
{
	private WavesFrame frame;

	public Vector2 Offset;

	private LerpHandler_Float lerper;

	private bool Exiting;

	private HeroXPPortraitManager heroguy;

	private HeroXPUIManager heroXPUIManager;

	private XPStateManager xpstatemanager;

	public HeroXPViewManager(Player player)
	{
		frame = new WavesFrame(RETURNFROMRAID_STATE.Frame_HeroXP, player);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, Sengine.ReferenceScreenRes.Y, 0f, 3f);
		Offset = new Vector2(0f, lerper.Value);
		Exiting = false;
		heroXPUIManager = new HeroXPUIManager(player);
		heroguy = new HeroXPPortraitManager(player);
		xpstatemanager = new XPStateManager();
	}

	public bool UpdateHeroXPViewManager(float DeltaTime, Player player)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		xpstatemanager.UpdateXPStateManager(player, Offset, DeltaTime);
		heroguy.UpdateHeroXPPortraitManager(DeltaTime);
		heroXPUIManager.UpdateHeroXPUIManager(DeltaTime, Offset, xpstatemanager, player);
		bool PressedPlay = false;
		bool PressedBack = false;
		bool PressedPlayLandBattle = false;
		frame.UpdateWavesFrame(player, ref PressedPlay, ref PressedBack, Offset, DeltaTime, ref PressedPlayLandBattle);
		if ((PressedBack || PressedPlay) && !Exiting)
		{
			Exiting = true;
			player.herostatusinfo.AddXP_AfterSinglePlayerMission(player);
			lerper.SetLerp(SetStartingSize: false, 0f, 1200f, 3f);
		}
		if (Exiting && lerper.Value > 768f)
		{
			result = true;
		}
		return result;
	}

	public void DrawHeroXPViewManager(SpriteBatch pointspritebatch)
	{
		frame.PreDrawWavesFrame(pointspritebatch, Offset);
		heroguy.DrawHeroXPPortraitManager(pointspritebatch, Offset);
		heroXPUIManager.DrawHeroXPUIManager(pointspritebatch, Offset);
		frame.DrawWavesFrame(pointspritebatch, Offset);
	}
}
