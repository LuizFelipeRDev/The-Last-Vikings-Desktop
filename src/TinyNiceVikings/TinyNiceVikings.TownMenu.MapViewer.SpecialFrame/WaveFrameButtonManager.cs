using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.MapViewer.PhoenixBar;
using TinyNiceVikings.TownMenu.ReturnFromRaid;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.TownMenu.MapViewer.SpecialFrame;

internal class WaveFrameButtonManager
{
	private UITextButton GoToWaterBattleButton;

	private UITextButton LandBattleButton;

	private UITextButton BackButton;

	private LerpHandler_Float lerper;

	private LerpHandler_Float LandBattleButtonLerper;

	private RETURNFROMRAID_STATE returnfromraidstate;

	private float ACtivationTimer;

	private float CullHeight;

	private AutoFireCheckBox autofirecheckbox;

	private PhoenixBarManager phoenixBarManager;

	public WaveFrameButtonManager(RETURNFROMRAID_STATE _returnfromraidstate, Player player)
	{
		returnfromraidstate = _returnfromraidstate;
		string title = "GO!";
		if (returnfromraidstate == RETURNFROMRAID_STATE.Frame_NewWeapon || returnfromraidstate == RETURNFROMRAID_STATE.Frame_ReturnFromBattleMapView || returnfromraidstate == RETURNFROMRAID_STATE.Frame_Recruits || returnfromraidstate == RETURNFROMRAID_STATE.Frame_HeroXP || returnfromraidstate == RETURNFROMRAID_STATE.Frame_NewHero || returnfromraidstate == RETURNFROMRAID_STATE.Frame_NewLBPower || returnfromraidstate == RETURNFROMRAID_STATE.EventsResults)
		{
			title = "OK";
		}
		else if (!FlagSettings.LandBattlesDisabled)
		{
			LandBattleButton = new UITextButton("TOWN");
			LandBattleButton.vLocation = new Vector2(674f, 730f);
		}
		GoToWaterBattleButton = new UITextButton(title);
		GoToWaterBattleButton.vLocation = new Vector2(874f, 730f);
		BackButton = new UITextButton(Localization.GetText(432));
		BackButton.vLocation = new Vector2(150f, 730f);
		lerper = new LerpHandler_Float();
		LandBattleButtonLerper = new LerpHandler_Float();
		if (returnfromraidstate == RETURNFROMRAID_STATE.Frame_NewWeapon || returnfromraidstate == RETURNFROMRAID_STATE.Frame_ReturnFromBattleMapView)
		{
			lerper.SetLerp(SetStartingSize: true, 512f, 512f, 3f);
			LandBattleButtonLerper.SetLerp(SetStartingSize: true, 512f, 512f, 3f);
		}
		if (returnfromraidstate == RETURNFROMRAID_STATE.Frame_GoToBattleMapView)
		{
			autofirecheckbox = new AutoFireCheckBox(player, BackButton.vLocation);
			phoenixBarManager = new PhoenixBarManager(player, BackButton.vLocation, autofirecheckbox.IsShowingHint);
		}
		CullHeight = Sengine.ReferenceScreenRes.Y - (float)FrameTop.BottomPiece.DrawRect.Height * FrameTop.BottomPiece.scale;
	}

	public void UpdateButtonManager(ref bool PressedPlay, ref bool PressedBack, Player player, Vector2 Offset, float DeltaTime, ref bool PressedPlayLandBattle, bool SkipUpdatingNonBackButtons)
	{
		if (returnfromraidstate == RETURNFROMRAID_STATE.Frame_GoToBattleMapView)
		{
			UpdateForNormal(ref PressedPlay, ref PressedBack, player, Offset, ref PressedPlayLandBattle, SkipUpdatingNonBackButtons);
		}
		else
		{
			UpdateForRevealingNewIconGet(DeltaTime, ref PressedBack, player, Offset);
		}
		bool flag = false;
		if (phoenixBarManager != null)
		{
			phoenixBarManager.UpdatePhoenixBarManager(DeltaTime, player, Offset);
			flag = phoenixBarManager.textfram.bActive;
		}
		if (autofirecheckbox != null && !flag)
		{
			autofirecheckbox.UpdateAutoFireCheckBox(DeltaTime, player, Offset);
		}
		if (player.player.touchinput.MultiTouchTapArray[0].X > 0f && player.player.touchinput.MultiTouchTapArray[0].Y > CullHeight)
		{
			player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-10000f, -100000f);
		}
		LandBattleButtonLerper.UpdateLerpHandler(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
	}

	private void UpdateForNormal(ref bool PressedPlay, ref bool PressedBack, Player player, Vector2 Offset, ref bool PressedPlayLandBattle, bool SkipUpdatingNonBackButtons)
	{
		if (!SkipUpdatingNonBackButtons)
		{
			PressedPlay = GoToWaterBattleButton.IsClicked(player.player.touchinput, Offset);
		}
		PressedBack = BackButton.IsClicked(player.player.touchinput, Offset);
		if (!FlagSettings.LandBattlesDisabled && LandBattleButton != null && !SkipUpdatingNonBackButtons)
		{
			PressedPlayLandBattle = LandBattleButton.IsClicked(player.player.touchinput, Offset);
		}
		if (player.inputmap.BackTapped && Offset.X == 0f)
		{
			player.inputmap.ConsumBackButton();
			PressedBack = true;
		}
		if (PressedPlayLandBattle)
		{
		}
		if (RouteSelectionManager.BlockStartingSeaBattle && !FlagSettings.AllowAllCheckPoints && !SkipUpdatingNonBackButtons)
		{
			PressedPlay = false;
			if (lerper.TargetValue == 0f)
			{
				lerper.SetLerp(SetStartingSize: false, 0f, 512f, 2f, ForceResetSpeed: true);
			}
		}
		else if (lerper.TargetValue != 0f)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, 0f, 2f, ForceResetSpeed: true);
		}
		if (RouteSelectionManager.BlockStartingLandBattle && !FlagSettings.AllowAllCheckPoints)
		{
			PressedPlayLandBattle = false;
			if (LandBattleButtonLerper.TargetValue == 0f)
			{
				LandBattleButtonLerper.SetLerp(SetStartingSize: false, 0f, 512f, 2f, ForceResetSpeed: true);
			}
		}
		else if (LandBattleButtonLerper.TargetValue != 0f)
		{
			LandBattleButtonLerper.SetLerp(SetStartingSize: false, 0f, 0f, 2f, ForceResetSpeed: true);
		}
	}

	private void UpdateForRevealingNewIconGet(float DeltaTIme, ref bool PressedBack, Player player, Vector2 Offset)
	{
		if (ACtivationTimer < 0.7f)
		{
			ACtivationTimer += DeltaTIme;
			if (ACtivationTimer >= 0.7f)
			{
				lerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f);
			}
			return;
		}
		ACtivationTimer += DeltaTIme;
		PressedBack = GoToWaterBattleButton.IsClicked(player.player.touchinput, Offset);
		if (player.inputmap.BackTapped && Offset.X == 0f)
		{
			player.inputmap.ConsumBackButton();
			PressedBack = true;
		}
		if (!(player.player.touchinput.MultiTouchTapArray[0].X >= 0f))
		{
		}
	}

	public void DrawButtonManager(SpriteBatch pointspritebatch, Vector2 Offset, bool SkipDrawingNonBackButtons)
	{
		if (returnfromraidstate == RETURNFROMRAID_STATE.Frame_GoToBattleMapView)
		{
			BackButton.DrawButton(pointspritebatch, Offset);
		}
		if (!SkipDrawingNonBackButtons)
		{
			GoToWaterBattleButton.DrawButton(pointspritebatch, Offset + new Vector2(0f, lerper.Value));
			if (!FlagSettings.LandBattlesDisabled && LandBattleButton != null)
			{
				LandBattleButton.DrawButton(pointspritebatch, Offset + new Vector2(0f, LandBattleButtonLerper.Value));
			}
		}
		bool flag = false;
		if (phoenixBarManager != null)
		{
			phoenixBarManager.DrawPhoenixBarManager(pointspritebatch, Offset);
			flag = phoenixBarManager.textfram.bActive;
		}
		if (autofirecheckbox != null && !flag)
		{
			autofirecheckbox.DrawAutoFireCheckBox(pointspritebatch, Offset);
		}
	}
}
