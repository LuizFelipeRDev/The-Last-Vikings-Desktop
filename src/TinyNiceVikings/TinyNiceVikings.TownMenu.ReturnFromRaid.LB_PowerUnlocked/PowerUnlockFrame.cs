using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.TownMenu.MapViewer;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.LB_PowerUnlocked;

internal class PowerUnlockFrame
{
	private WavesFrame frame;

	public Vector2 Offset;

	private LerpHandler_Float lerper;

	private LandBattleIcon landbattleicon;

	private bool Exiting;

	private LerpHandler_Float lerperForHeroCentering;

	public PowerUnlockFrame(Player player, HeroSkillPrimaryType skilltoshow)
	{
		landbattleicon = new LandBattleIcon(skilltoshow);
		float num = 300f;
		lerperForHeroCentering = new LerpHandler_Float();
		if (num < 0f)
		{
			lerperForHeroCentering.SetLerp(SetStartingSize: false, 0f, num, 3f);
		}
		frame = new WavesFrame(RETURNFROMRAID_STATE.Frame_NewLBPower, player);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, Sengine.ReferenceScreenRes.Y, 0f, 1f);
		Offset = new Vector2(0f, lerper.Value);
		Exiting = false;
	}

	public bool UpdateHeroViewFrameManager(float DeltaTime, Player player)
	{
		bool result = false;
		lerperForHeroCentering.UpdateLerpHandler(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		bool PressedPlay = false;
		bool PressedBack = false;
		bool PressedPlayLandBattle = false;
		frame.UpdateWavesFrame(player, ref PressedPlay, ref PressedBack, Offset, DeltaTime, ref PressedPlayLandBattle);
		if ((PressedBack || PressedPlay) && !Exiting)
		{
			Exiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 1200f, 1f);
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
		frame.PreDrawWavesFrame(pointspritebatch, Offset);
		frame.DrawWavesFrame(pointspritebatch, Offset);
		landbattleicon.DrawLandBattleIcon(pointspritebatch, Offset + new Vector2(184f, lerperForHeroCentering.Value));
	}
}
