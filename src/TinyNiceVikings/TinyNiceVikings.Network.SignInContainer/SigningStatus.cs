namespace TinyNiceVikings.Network.SignInContainer;

internal enum SigningStatus
{
	None,
	TryingToLogIn,
	LogInsuccess_Facebook,
	LogInSuccess_GUID,
	LogInSuccess_Pixona
}
