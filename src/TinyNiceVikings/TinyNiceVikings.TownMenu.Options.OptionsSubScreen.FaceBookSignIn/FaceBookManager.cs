using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.FaceBookSignIn;

internal class FaceBookManager
{
	private bool Exiting;

	private PixonaSignInManager trytosigninmanager;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	public FaceBookManager(Player player)
	{
		Exiting = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		Offset = new Vector2(0f, lerper.Value);
		if (FlagSettings.SkipFaceBook)
		{
		}
	}

	public bool UpdateFaceBookManager(TouchInput touchinput, float DeltaTime, out bool StartedExit, Player player)
	{
		bool result = false;
		StartedExit = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		if (!Exiting & StartedExit)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f, ForceResetSpeed: true);
			StartedExit = true;
			touchinput.ReleaseTapArray[0] = new Vector2(-10000f, -10000f);
			Exiting = true;
		}
		if (Exiting && lerper.Value < -1000f)
		{
			result = true;
		}
		return result;
	}

	public void DrawFaceBookManager(SpriteBatch pointspritebatch)
	{
	}
}
