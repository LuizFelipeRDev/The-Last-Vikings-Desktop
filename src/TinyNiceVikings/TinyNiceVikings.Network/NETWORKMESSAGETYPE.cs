namespace TinyNiceVikings.Network;

public enum NETWORKMESSAGETYPE
{
	EventUpdate,
	VersionMessage,
	GeneralNotification,
	TargettedNotification,
	LostRelic,
	BestRunBeaten,
	NewFriendStartedPlaying,
	PrizeWin,
	SpecialIAPOffer,
	LeaderBoardCheat_ResetScoreToSuppliedValue,
	ServerPurchaseNotAvailable,
	PVP_BattleResult,
	PixonaUIDReplaced,
	VikingsUIDReplaced,
	None
}
