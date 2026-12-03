using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.MapViewer.Icons;
using TinyNiceVikings.TownMenu.MapViewer.Waves;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen;
using TinyNiceVikings.TownMenu.ReturnFromRaid;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.TownMenu.MapViewer;

internal class MapViewManager
{
	private WaveManager wavemanager;

	private WavesFrame waveframe;

	private TreasureTrackerCountdownWidget treasureTrackerFrame;

	private LerpHandler_Float VerticalMasterLerper;

	private Vector2 VerticalOffset;

	private bool Exiting_Back;

	private Vector2 DragOffset;

	private float DragYMax;

	private MapViewMode mapviewmode;

	internal static IconPopUpManager iconpopupmamanger;

	internal static float NewIconYPosition;

	public MapViewManager(Player player, MapViewMode _mapviewmode = MapViewMode.LeavingTownView)
	{
		SummaryScreenManager.RevisedSummaryIsActive = false;
		RouteSelectionManager.SetIndexForTown(0);
		RouteSelectionManager.SelectedWaveFromMapScreen = 0;
		RouteSelectionManager.SkipThisIconFromSpawning = false;
		mapviewmode = _mapviewmode;
		iconpopupmamanger = new IconPopUpManager();
		NewIconYPosition = 0f;
		RETURNFROMRAID_STATE returnfromraidstate = RETURNFROMRAID_STATE.Frame_GoToBattleMapView;
		if (mapviewmode == MapViewMode.ReturningFromRaidView)
		{
			returnfromraidstate = RETURNFROMRAID_STATE.Frame_ReturnFromBattleMapView;
		}
		waveframe = new WavesFrame(returnfromraidstate, player);
		wavemanager = new WaveManager(player, mapviewmode);
		VerticalMasterLerper = new LerpHandler_Float();
		VerticalMasterLerper.SetLerp(SetStartingSize: true, Sengine.ReferenceScreenRes.Y, 0f, 3f);
		Exiting_Back = false;
		DragYMax = wavemanager.FullHeight;
		DragYMax -= Sengine.ReferenceScreenRes.Y;
		DragYMax = 0f - DragYMax;
		DragYMax -= 200f;
		DragYMax *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		if (mapviewmode != MapViewMode.ReturningFromRaidView && NewIconYPosition > 500f)
		{
			DragOffset.Y = 0f - (NewIconYPosition - 300f);
		}
		treasureTrackerFrame = new TreasureTrackerCountdownWidget(player.checkInSystem);
	}

	public void UpdateMapViewManager(float DeltaTime, Player player, out bool GoToGameNow, out bool GoBackNow, out bool GoToLandBattleNow, bool SkipUpdatingNonBackButtons, ref HSData hsdata)
	{
		GoToGameNow = false;
		GoBackNow = false;
		bool PressedPlay = false;
		bool PressedBack = false;
		bool PressedPlayLandBattle = false;
		SummaryScreenManager.UpdateSummaryScreenManager(DeltaTime, player, out PressedPlay, out PressedPlayLandBattle, ref hsdata);
		iconpopupmamanger.UpdateIconPopUpManager(DeltaTime, player);
		if (mapviewmode == MapViewMode.ReturningFromRaidView)
		{
			if (NewIconYPosition > 500f)
			{
				DragOffset.Y = 0f - (NewIconYPosition - 300f);
			}
		}
		else if (DragYMax < 0f && !SummaryScreenManager.RevisedSummaryIsActive)
		{
			DragOffset.Y += SpringDrag.UpdateSpringyDrag(player.player.touchinput.DragActive, player.player.touchinput.DragVectorThisFrame.Y, 100f, DragYMax, 0f, DragOffset.Y);
		}
		VerticalMasterLerper.UpdateLerpHandler(DeltaTime);
		VerticalOffset = new Vector2(0f, VerticalMasterLerper.Value);
		waveframe.UpdateWavesFrame(player, ref PressedPlay, ref PressedBack, VerticalOffset, DeltaTime, ref PressedPlayLandBattle, SkipUpdatingNonBackButtons);
		if (player.checkInSystem.AllowTreasureTracker(player))
		{
			treasureTrackerFrame.UpdateTreasureTrackerFrame(DeltaTime, player.checkInSystem);
		}
		if (SummaryScreenManager.RevisedSummaryIsActive)
		{
			PressedBack = false;
		}
		wavemanager.UpdateWaveManager(DeltaTime, player, VerticalOffset + DragOffset, ref hsdata);
		if (PressedBack && !Exiting_Back)
		{
			Exiting_Back = true;
			VerticalMasterLerper.SetLerp(SetStartingSize: false, 0f, Sengine.ReferenceScreenRes.Y + 200f, 3f, ForceResetSpeed: true);
		}
		if (Exiting_Back && VerticalMasterLerper.Value > Sengine.ReferenceScreenRes.Y)
		{
			GoBackNow = true;
		}
		GoToLandBattleNow = PressedPlayLandBattle;
		GoToGameNow = PressedPlay;
	}

	public void DrawMapViewManager(SpriteBatch pointspritebatch, Player player, bool SkipDrawingNonBackButtons = false)
	{
		waveframe.PreDrawWavesFrame(pointspritebatch, VerticalOffset);
		wavemanager.DrawWaveManager(pointspritebatch, VerticalOffset + DragOffset, mapviewmode);
		waveframe.DrawWavesFrame(pointspritebatch, VerticalOffset, SkipDrawingNonBackButtons);
		if (player.checkInSystem.AllowTreasureTracker(player))
		{
			treasureTrackerFrame.DrawTreasureTrackerFrame(pointspritebatch, VerticalOffset + new Vector2(waveframe.FrameTopRightPieceRightEdge, waveframe.FrameTopMiddlePieceBottomEdge), player);
		}
		iconpopupmamanger.DrawIconPopUpManager(pointspritebatch);
		SummaryScreenManager.DrawSummaryScreenManager(pointspritebatch);
	}
}
