using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC.Inoready;

internal class InOreadyManager
{
	private OreadyButtons oreadybuttons;

	private InOreadyValkyrie valkyrie;

	private bool Exiting;

	private GetFriendsFromGCState waitingstate;

	private float WaitForFriendsTimer;

	public InOreadyManager()
	{
		valkyrie = new InOreadyValkyrie();
		oreadybuttons = new OreadyButtons();
		Exiting = false;
		waitingstate = GetFriendsFromGCState.WaitingForPlayerInput;
	}

	public bool UpdateInOreadyManager(float DeltaTime, Player player)
	{
		bool result = false;
		valkyrie.UpdateValkyrieWithTextBox(DeltaTime);
		if (waitingstate == GetFriendsFromGCState.WaitingForPlayerInput)
		{
			oreadybuttons.UpdateOreadyButtons(DeltaTime, out var Synch, out var Back);
			if (Back && !Exiting)
			{
				valkyrie.Exit();
				Exiting = true;
				oreadybuttons.LerpOff(LerpOff: true);
			}
			if (Synch && !Exiting)
			{
				waitingstate = GetFriendsFromGCState.WaitingToGatherFriends;
				bool startedSynchOK_NoError = GoogleFriends.StartSynchingFriends(player);
				valkyrie.StartSynching(startedSynchOK_NoError);
			}
		}
		if (waitingstate == GetFriendsFromGCState.WaitingToGatherFriends)
		{
			WaitForFriendsTimer += DeltaTime;
			if (!GoogleFriends.UpdateGoogleFriends(player))
			{
				if (GoogleFriends.GCfriends != null)
				{
					if (GoogleFriends.GCfriends.Length == 0)
					{
						valkyrie.StartGettingFriendsWithPixonaServer(ArrayWasLongerThanZero: false, NoNewFriends: true, HadZeroFriendsInFriendsList: true, ListWasNull: false);
					}
					else
					{
						int num = 0;
						for (int i = 0; i < GoogleFriends.GCfriends.Length; i++)
						{
							if (player.friendslist.TryToAddFriendFromFromSpringCenter(GoogleFriends.GCfriends[i]))
							{
								num++;
							}
						}
						bool noNewFriends = num > 0;
						if (GoogleFriends.GCfriends.Length != 0)
						{
							waitingstate = GetFriendsFromGCState.WaitingToRegisterFreindsWIthPixona;
							valkyrie.StartGettingFriendsWithPixonaServer(ArrayWasLongerThanZero: true, noNewFriends, HadZeroFriendsInFriendsList: false, ListWasNull: false);
						}
						else
						{
							valkyrie.StartGettingFriendsWithPixonaServer(ArrayWasLongerThanZero: false, noNewFriends, HadZeroFriendsInFriendsList: false, ListWasNull: false);
						}
					}
				}
				else
				{
					valkyrie.StartGettingFriendsWithPixonaServer(ArrayWasLongerThanZero: false, NoNewFriends: false, HadZeroFriendsInFriendsList: false, ListWasNull: true);
				}
			}
			else if (!(WaitForFriendsTimer > 5f))
			{
			}
		}
		return result;
	}

	public void DrawInOreadyManager(SpriteBatch pointspritebatch, Vector2 LateralOffset)
	{
		valkyrie.DrawValkyrieWithTextBox(pointspritebatch, LateralOffset);
		oreadybuttons.DrawOreadyButtons(pointspritebatch);
	}
}
