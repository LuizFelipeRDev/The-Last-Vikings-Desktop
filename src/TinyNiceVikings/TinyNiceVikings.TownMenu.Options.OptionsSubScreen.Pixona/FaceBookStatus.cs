namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

internal enum FaceBookStatus
{
	None,
	WaitingForSginInResponse,
	SignInSuccessGettingDeatails,
	CancelledOrFailedToSignIn,
	GotDetailsFromFacebook,
	FailedToGetDetailsFromFacebook,
	SelectingFriendsForBattle,
	FailedTopSelectFriendsForBattleAsNotSignedIn,
	FriendsWereSelectd,
	NoFriendsWereSelected_UserCancelled,
	NoFriendsWereSelected_UserCancelled_PossibleError
}
