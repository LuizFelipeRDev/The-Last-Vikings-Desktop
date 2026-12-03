using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC.Btns;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC.TempBlock;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC;

internal class GPGS_GCManager
{
	private bool Exiting;

	private SubScreenTitle subscreenheading;

	private SignInToGPGSStuff signingpgsstuff;

	private bool ShowingSignInStuff;

	private TBmanager tbmanager;

	private ButtonManager buttonmanager;

	internal static string GetLEaderboardID()
	{
		return "CgkI6q2495EREAIQHw";
	}

	public GPGS_GCManager(Player player)
	{
		subscreenheading = new SubScreenTitle(SignInSCreenState.GPGS_GAmeCentre);
		if (FlagSettings.NewSignIn_BlockSubAccoung)
		{
			tbmanager = new TBmanager();
		}
		else if (!SpringCenterManager.Instance().IsSignedIn())
		{
			ShowingSignInStuff = true;
			signingpgsstuff = new SignInToGPGSStuff(player);
		}
		buttonmanager = new ButtonManager();
	}

	public bool Updatefacegogs_gcManager(float DeltaTime, Player player, Vector2 Offset)
	{
		bool result = false;
		if (FlagSettings.NewSignIn_BlockSubAccoung)
		{
			result = tbmanager.UpdateTBmanager(DeltaTime, player, Offset);
		}
		else
		{
			if (ShowingSignInStuff)
			{
				if (signingpgsstuff.UpdateSignInToGPGSButton(DeltaTime, player) && SpringCenterManager.Instance().IsSignedIn())
				{
					ShowingSignInStuff = false;
				}
				else
				{
					result = true;
				}
			}
			if (!ShowingSignInStuff && Offset.X == 0f && !Exiting && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
			{
				Exiting = true;
				result = true;
			}
		}
		buttonmanager.UpdateButtonManager(DeltaTime, player, Offset);
		return result;
	}

	public void Drawgogs_gcManager(Vector2 LateralOffset, SpriteBatch pointspritebatch)
	{
		subscreenheading.DrawSubScreenTitle(LateralOffset, pointspritebatch);
		if (FlagSettings.NewSignIn_BlockSubAccoung)
		{
			tbmanager.DrawTBmanager(pointspritebatch);
		}
		else if (ShowingSignInStuff)
		{
			signingpgsstuff.DrawSignInToGPGSStuff(pointspritebatch, LateralOffset);
		}
		buttonmanager.DrawButtonManager(pointspritebatch, LateralOffset);
	}
}
