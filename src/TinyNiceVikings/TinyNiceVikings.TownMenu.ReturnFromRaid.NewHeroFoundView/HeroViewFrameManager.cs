using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.MapViewer;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.NewHeroFoundView;

internal class HeroViewFrameManager
{
	private WavesFrame frame;

	public Vector2 Offset;

	private LerpHandler_Float lerper;

	private HeroIconManager heroicons;

	private bool Exiting;

	private LerpHandler_Float lerperForHeroCentering;

	public HeroViewFrameManager(Player player, ref HSData hsdata)
	{
		heroicons = new HeroIconManager(player, 3f, _IsForReveal: true, ref hsdata, out var HeightOfFirstNew, out var HeightOfFirstUpgrade, _IsForHeroPartyPVPAssignment: false, IsForLandBattleSiegeTower: false);
		HeightOfFirstUpgrade = 0f - (HeightOfFirstNew - Sengine.ReferenceScreenRes.Y * 0.3f);
		lerperForHeroCentering = new LerpHandler_Float();
		if (HeightOfFirstUpgrade < 0f)
		{
			lerperForHeroCentering.SetLerp(SetStartingSize: false, 0f, HeightOfFirstUpgrade, 3f);
		}
		frame = new WavesFrame(RETURNFROMRAID_STATE.Frame_NewHero, player);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, Sengine.ReferenceScreenRes.Y, 0f, 3f);
		Offset = new Vector2(0f, lerper.Value);
		Exiting = false;
	}

	public bool UpdateHeroViewFrameManager(float DeltaTime, Player player)
	{
		bool result = false;
		lerperForHeroCentering.UpdateLerpHandler(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		heroicons.UpdateHeroIconManagerForReveal(DeltaTime);
		bool PressedPlay = false;
		bool PressedBack = false;
		bool PressedPlayLandBattle = false;
		frame.UpdateWavesFrame(player, ref PressedPlay, ref PressedBack, Offset, DeltaTime, ref PressedPlayLandBattle);
		if ((PressedBack || PressedPlay) && !Exiting)
		{
			Exiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 1200f, 3f);
		}
		if (Exiting && lerper.Value > 768f)
		{
			result = true;
		}
		return result;
	}

	public void PreDrawHeroViewFrameManager(SpriteBatch pointspritebatch)
	{
		frame.PreDrawWavesFrame(pointspritebatch, Offset);
	}

	public void DrawHeroViewFrameManager(SpriteBatch pointspritebatch)
	{
		heroicons.DrawHeroIconManager(pointspritebatch, Offset + new Vector2(184f, lerperForHeroCentering.Value));
		frame.DrawWavesFrame(pointspritebatch, Offset);
	}
}
