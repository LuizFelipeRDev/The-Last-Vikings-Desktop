using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Spring.Comms;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.FaceBookSignin;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FacBk;

internal class faceBookManager
{
	private bool Exiting;

	private bool IsSignedInToFaceBook;

	private bool IsWaiting;

	private FaceBookSingInDisplay Faceboookwaitingmanager;

	private SubScreenTitle subscreenheading;

	private SignInForFirstTimeManager signinfirsttime;

	private HasFaceBookManager hasfacebookmanager;

	public faceBookManager(Player player)
	{
		subscreenheading = new SubScreenTitle(SignInSCreenState.FaceBook);
		bool HasThisID = false;
		player.socialData.GetThisUID(SocialType.Facebook, out HasThisID);
		IsSignedInToFaceBook = HasThisID;
		if (!IsSignedInToFaceBook)
		{
			signinfirsttime = new SignInForFirstTimeManager(player);
		}
		else
		{
			hasfacebookmanager = new HasFaceBookManager();
		}
	}

	public bool UpdatefaceBookManager(float DeltaTime, Player player, Vector2 LateralOffset)
	{
		bool flag = false;
		if (!IsSignedInToFaceBook)
		{
			flag = signinfirsttime.UpdateSignInForFirstTimeManager(DeltaTime, player, LateralOffset);
			if (flag)
			{
				bool HasThisID = false;
				player.socialData.GetThisUID(SocialType.Facebook, out HasThisID);
				if (HasThisID)
				{
					flag = false;
					IsSignedInToFaceBook = true;
					hasfacebookmanager = new HasFaceBookManager();
				}
			}
		}
		if (IsSignedInToFaceBook)
		{
			flag = hasfacebookmanager.UpdateHasFaceBookManager(DeltaTime, LateralOffset, player);
		}
		return flag;
	}

	public void DrawfaceBookManager(SpriteBatch pointspritebatch, Vector2 LateralOffset)
	{
		subscreenheading.DrawSubScreenTitle(LateralOffset, pointspritebatch);
		if (!IsSignedInToFaceBook)
		{
			signinfirsttime.DrawSignInForFirstTimeManager(pointspritebatch, LateralOffset);
		}
		else
		{
			hasfacebookmanager.DrawHasFaceBookManager(pointspritebatch, LateralOffset);
		}
	}
}
