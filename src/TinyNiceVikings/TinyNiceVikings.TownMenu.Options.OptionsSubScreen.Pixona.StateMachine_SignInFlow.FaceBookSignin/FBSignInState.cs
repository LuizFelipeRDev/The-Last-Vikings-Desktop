namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.FaceBookSignin;

internal enum FBSignInState
{
	FadingIn,
	WaitingFOrFaceBook,
	ErrorMessageDisaplay,
	WaitingToExitAfterSuccess,
	WaitingToExitAfterFail,
	None
}
