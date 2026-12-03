using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.PVPRaid.QuitBackToMenu;
using TinyNiceVikings.PVPRaid.SignInDisplay;

namespace TinyNiceVikings.PVPRaid;

internal class PreBattleMenuFlowManager
{
	private PVP_OponentPicker pvpopponentpicker;

	private SigninDisplayManager signindisplaymanager;

	private QuitBackToMenuManager quitbacktomenumanager;

	public void UpdatePreBattleMenuFlow(ref PVPGameState pvpgamestate, Player player, float DeltaTime)
	{
		if (pvpgamestate == PVPGameState.SigningSetUp)
		{
			if (Game1.signincontroller.IsSignedIn)
			{
				pvpgamestate = PVPGameState.PickOponentSetUp;
			}
			else
			{
				signindisplaymanager = new SigninDisplayManager(player);
				pvpgamestate = PVPGameState.SignIn;
			}
		}
		if (pvpgamestate == PVPGameState.SignIn && signindisplaymanager.UpdateSigninDisplayManager(DeltaTime, player.player.touchinput, player))
		{
			if (Game1.signincontroller.IsSignedIn)
			{
				pvpgamestate = PVPGameState.PickOponentSetUp;
			}
			else
			{
				pvpgamestate = PVPGameState.QuitBackToMenuSetUp;
			}
		}
		if (pvpgamestate == PVPGameState.QuitBackToMenuSetUp || pvpgamestate == PVPGameState.QuitBackToMenu)
		{
			if (pvpgamestate == PVPGameState.QuitBackToMenuSetUp)
			{
				pvpgamestate = PVPGameState.QuitBackToMenu;
				quitbacktomenumanager = new QuitBackToMenuManager();
			}
			quitbacktomenumanager.UpdateQuitBackToMenuManager(DeltaTime, player, ref pvpgamestate);
		}
		if (pvpgamestate == PVPGameState.PickOponentSetUp || pvpgamestate == PVPGameState.PickOponent)
		{
			if (pvpgamestate == PVPGameState.PickOponentSetUp)
			{
				PVP_RaidCameraManager.StartLerpForCamearAfterSignInAndBoatGoesToPier();
				pvpopponentpicker = new PVP_OponentPicker();
				pvpgamestate = PVPGameState.PickOponent;
			}
			pvpopponentpicker.UpdatePVP_OponentPicker(out var PlayerCancelledPickingOpponent, ref pvpgamestate);
			if (PlayerCancelledPickingOpponent)
			{
				pvpgamestate = PVPGameState.QuitBackToMenuSetUp;
			}
		}
	}

	public void DrawPreBattleMenuManager(PVPGameState pvpgamestate, SpriteBatch pointspritebatch)
	{
		switch (pvpgamestate)
		{
		case PVPGameState.SignIn:
			signindisplaymanager.DrawSigninDisplayManager(pointspritebatch);
			break;
		case PVPGameState.PickOponent:
			pvpopponentpicker.DrawPVP_OponentPicker(pointspritebatch);
			break;
		case PVPGameState.QuitBackToMenu:
			quitbacktomenumanager.DrawQuitBackToMenuManager(pointspritebatch);
			break;
		}
	}
}
