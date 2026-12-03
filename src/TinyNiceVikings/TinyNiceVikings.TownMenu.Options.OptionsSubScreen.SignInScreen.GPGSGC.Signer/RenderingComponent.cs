using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC.Signer;

internal class RenderingComponent
{
	private ValkyrieMessages valkyriemesage;

	private UITextButton button;

	private LerpHandler_Float lerper;

	public RenderingComponent()
	{
		valkyriemesage = new ValkyrieMessages();
		button = ButtonGetter.GetBackButton();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: false, 200f, 0f, 3f);
	}

	public void Exit()
	{
		valkyriemesage.Exit();
	}

	public void UpdateRenderingComponent(DoingSystemSPecificSignin signininstate, Player player, float DeltaTime, ErrorForThisScreen errortype)
	{
		valkyriemesage.UpdateValkyrieMessages(DeltaTime, player, signininstate, errortype);
		lerper.UpdateLerpHandler(DeltaTime);
	}

	public void DrawRenderingComponent(Vector2 LateralOffset, SpriteBatch pointspritebatch)
	{
		valkyriemesage.DrawValkyrieMessages(pointspritebatch, LateralOffset);
	}
}
