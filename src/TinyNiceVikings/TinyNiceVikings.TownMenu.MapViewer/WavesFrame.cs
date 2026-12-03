using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.MapViewer.Icons;
using TinyNiceVikings.TownMenu.MapViewer.SpecialFrame;
using TinyNiceVikings.TownMenu.ReturnFromRaid;

namespace TinyNiceVikings.TownMenu.MapViewer;

internal class WavesFrame
{
	private FrameTop frametop;

	private WaveFrameButtonManager waveframebuttonmanager;

	public float FrameTopMiddlePieceBottomEdge => frametop.MiddlePieceBottomEdge;

	public float FrameTopRightPieceRightEdge => frametop.RightPieceRightEdge;

	public WavesFrame(RETURNFROMRAID_STATE returnfromraidstate, Player player)
	{
		frametop = new FrameTop(PositionSetUp.IconLayoutMaxWidth + 200f, returnfromraidstate);
		waveframebuttonmanager = new WaveFrameButtonManager(returnfromraidstate, player);
	}

	public void UpdateWavesFrame(Player player, ref bool PressedPlay, ref bool PressedBack, Vector2 Offset, float DeltaTime, ref bool PressedPlayLandBattle, bool SkipUpdatingNonBackButtons = false)
	{
		waveframebuttonmanager.UpdateButtonManager(ref PressedPlay, ref PressedBack, player, Offset, DeltaTime, ref PressedPlayLandBattle, SkipUpdatingNonBackButtons);
	}

	public void PreDrawWavesFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X += 512f;
		frametop.PreDrawFrameTop(pointspritebatch, Offset);
	}

	public void DrawWavesFrame(SpriteBatch pointspritebatch, Vector2 Offset, bool SkipDrawingNonBackButtons = false)
	{
		frametop.DrawFrameTop(pointspritebatch, Offset);
		waveframebuttonmanager.DrawButtonManager(pointspritebatch, Offset, SkipDrawingNonBackButtons);
	}
}
