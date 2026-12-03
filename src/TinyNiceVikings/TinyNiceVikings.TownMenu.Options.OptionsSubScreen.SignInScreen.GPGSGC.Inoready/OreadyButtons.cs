using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC.Inoready;

internal class OreadyButtons
{
	private UITextButton Bckbtn;

	private LerpHandler_Float BK_lerper;

	private LerpHandler_Float Synch_lerper;

	private UITextButton SynchBtn;

	private bool BlockSynch;

	private bool BlockBack;

	public OreadyButtons()
	{
		Bckbtn = ButtonGetter.GetBackButton();
		BK_lerper = new LerpHandler_Float();
		Synch_lerper = new LerpHandler_Float();
		Synch_lerper.SetLerp(SetStartingSize: true, 300f, 0f, 3f);
		BK_lerper.SetLerp(SetStartingSize: true, 300f, 0f, 3f);
		SynchBtn = new UITextButton("SYNC FRIENDS");
		SynchBtn.vLocation = new Vector2(824f, 675f);
		BlockSynch = false;
		BlockBack = false;
	}

	public void UpdateOreadyButtons(float DeltaTime, out bool Synch, out bool Back)
	{
		Back = BK_lerper.UpdateLerpHandler(DeltaTime);
		Synch = Synch_lerper.UpdateLerpHandler(DeltaTime);
	}

	public void LerpOff(bool LerpOff)
	{
		if (LerpOff)
		{
			Synch_lerper.SetLerp(SetStartingSize: false, 0f, 300f, 3f);
			BK_lerper.SetLerp(SetStartingSize: false, 0f, 300f, 3f);
		}
	}

	public void DrawOreadyButtons(SpriteBatch pointspritebatch)
	{
		Bckbtn.DrawButton(pointspritebatch, new Vector2(0f, BK_lerper.Value));
		SynchBtn.DrawButton(pointspritebatch, new Vector2(0f, Synch_lerper.Value));
	}
}
