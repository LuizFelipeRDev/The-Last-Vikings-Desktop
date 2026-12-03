namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow;

internal enum PixonaSignInState
{
	FaceBookSignInSetUp,
	FaceBookSignIn,
	PixonaSigninSetUp,
	PixonaSignin,
	LaunchFreidnPickerSetUp,
	LaunchFreidnPicker,
	NotSignedIn_TryToSignIn,
	NotSignedIn_TryToSignInSetUp,
	FaceBookSignInFailedSetUp,
	FaceBookSignInFailed,
	SignedIn_PixonaAppNeedsToBeDownloadedSetUp,
	SignedIn_PixonaAppNeedsToBeDownloaded,
	SignedIn_LaunchPixonaSetUp,
	SignedIn_LaunchPixona,
	None
}
