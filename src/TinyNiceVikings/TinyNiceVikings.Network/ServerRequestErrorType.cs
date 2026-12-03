namespace TinyNiceVikings.Network;

public enum ServerRequestErrorType
{
	NoError_EverythingIsGreat,
	NoInternet,
	ServerTimeOut,
	Facebook_WrongPixID,
	Facebook_RejectAToken,
	Lerderboard_PlayerCheated,
	LocalGamesideTimeOut,
	NoCloudSaveWasFoundToDownload,
	RelicWasNotSmashed_SomeoneElseJustSMashedIt_TryAgain,
	PollInbox_NoNewMessages,
	NoEventWasFound,
	SerchByFriendCode_UserDidNotExist,
	EventWasNoLongerRunningWhenScoreWasSubmitted,
	EventNoMoreAttempts,
	Unnasigned_None
}
