using System;
using System.Collections.Generic;
using GooglePlayServices;
using TinyNiceVikings;

public class SpringCenterManager
{
	public class FriendData
	{
		public string id;

		public string displayName;
	}

	public delegate void OnRetrievedFriendsData(FriendData[] _friends);

	public class ScoreSubmissionData
	{
		public string category;

		public int value;

		public ScoreSubmissionData()
		{
			category = "";
			value = 0;
		}

		public ScoreSubmissionData(ScoreSubmissionData _rhs)
		{
			category = _rhs.category;
			value = _rhs.value;
		}
	}

	public class AchievementSubmissionData
	{
		public string identifier;

		public float value;

		public AchievementSubmissionData()
		{
			identifier = "";
			value = 0f;
		}

		public AchievementSubmissionData(AchievementSubmissionData _rhs)
		{
			identifier = _rhs.identifier;
			value = _rhs.value;
		}
	}

	public enum SignInStatusKind
	{
		NONE,
		SIGNING_IN,
		SIGN_IN_SUCCEEDED,
		SIGN_IN_FAILED,
		COUNT
	}

	public enum ShowAchievementsStatusKind
	{
		NONE,
		SHOWING_ACHIEVEMENTS,
		SHOWING_ACHIEVEMENTS_DONE,
		COUNT
	}

	public enum ShowLeaderboardsStatusKind
	{
		NONE,
		SHOWING_LEADERBOARDS,
		SHOWING_LEADERBOARDS_DONE,
		COUNT
	}

	public enum SubmittingScoreStatusKind
	{
		NONE,
		SUBMITTING_SCORE,
		SUBMITTING_SCORE_SUCCEEDED,
		SUBMITTING_SCORE_FAILED,
		COUNT
	}

	public enum SubmittingScoreChainedStatusKind
	{
		NONE,
		SUBMITTING_SCORE_CHAINED,
		SUBMITTING_SCORE_CHAINED_SUCCEEDED,
		SUBMITTING_SCORE_CHAINED_FAILED,
		COUNT
	}

	public enum SubmittingAchievementStatusKind
	{
		NONE,
		SUBMITTING_ACHIEVEMENT,
		SUBMITTING_ACHIEVEMENT_SUCCEEDED,
		SUBMITTING_ACHIEVEMENT_FAILED,
		COUNT
	}

	public enum SubmittingAchievementChainedStatusKind
	{
		NONE,
		SUBMITTING_ACHIEVEMENT_CHAINED,
		SUBMITTING_ACHIEVEMENT_CHAINED_SUCCEEDED,
		SUBMITTING_ACHIEVEMENT_CHAINED_FAILED,
		COUNT
	}

	private static SpringCenterManager self = new SpringCenterManager();

	public static SignInStatusKind lastKnownSignInStatus;

	public static ShowAchievementsStatusKind lastKnownShowAchievementsStatus;

	public static ShowLeaderboardsStatusKind lastKnownShowLeaderboardsStatus;

	public static SubmittingScoreStatusKind lastKnownSubmittingScoreStatus;

	public static SubmittingScoreChainedStatusKind lastKnownSubmittingScoreChainedStatus;

	public static SubmittingAchievementStatusKind lastKnownSubmittingAchievementStatus;

	public static SubmittingAchievementChainedStatusKind lastKnownSubmittingAchievementChainedStatus;

	private static GooglePlayServicesManager gpgsm;

	public static SpringCenterManager Instance()
	{
		return self;
	}

	private SpringCenterManager()
	{
	}

	public static void OnCreate(object _mainActivity)
	{
		gpgsm = new GooglePlayServicesManager(_mainActivity);
		gpgsm.onConnected = GPGS_OnConnected;
		gpgsm.onConnectionFailed = GPGS_OnConnectionFailed;
		gpgsm.onConnectionSuspended = GPGS_OnConnectionSuspended;
		gpgsm.onDisconnected = GPGS_OnDisconnected;
		gpgsm.onDoneShowingAchievements = GPGS_OnDoneShowingAchievements;
		gpgsm.onDoneShowingLeaderboards = GPGS_OnDoneShowingLeaderboards;
	}

	private static void GPGS_OnConnected(string _playerID, string _playerDisplayName)
	{
		Console.WriteLine("GPGS_OnConnected: playerID=" + _playerID + ",playerName=" + _playerDisplayName);
		Achievements_tlv.HasEverSignedInToGPGS_Android = true;
	}

	private static void GPGS_OnConnectionFailed()
	{
		Console.WriteLine("GPGS_OnConnectionFailed");
		Achievements_tlv.HasEverSignedInToGPGS_Android = false;
	}

	private static void GPGS_OnConnectionSuspended()
	{
		Console.WriteLine("GPGS_OnConnectionSuspended");
	}

	private static void GPGS_OnDisconnected()
	{
		Console.WriteLine("GPGS_OnDisconnected");
	}

	private static void GPGS_OnDoneShowingAchievements()
	{
		Console.WriteLine("GPGS_OnDoneShowingAchievements");
	}

	private static void GPGS_OnDoneShowingLeaderboards()
	{
		Console.WriteLine("GPGS_OnDoneShowingLeaderboards");
	}

	public bool IsSignedIn()
	{
		return gpgsm.IsConnected;
	}

	public void SignIn()
	{
		gpgsm.Connect();
	}

	public void SignOut()
	{
		gpgsm.Disconnect();
	}

	public string GetPlayerID()
	{
		if (gpgsm.IsConnected)
		{
			return gpgsm.GetPlayerID();
		}
		return null;
	}

	public string GetPlayerName()
	{
		if (gpgsm.IsConnected)
		{
			return gpgsm.GetPlayerName();
		}
		return null;
	}

	public void LoadFriendsData(OnRetrievedFriendsData _onRetrievedFriendsData)
	{
	}

	public void LoadEvents()
	{
		if (IsSignedIn())
		{
			gpgsm.LoadEvents();
		}
	}

	public void SubmitEvent(string _eventID, int _incrementValue)
	{
		if (_incrementValue <= 0)
		{
			Console.WriteLine("SubmitEvent skipped (requires positive increment value)");
		}
		else if (IsSignedIn())
		{
			gpgsm.SubmitEvent(_eventID, _incrementValue);
		}
	}

	public void ShowAchievements()
	{
		if (IsSignedIn())
		{
			gpgsm.ShowAchievements();
		}
	}

	public void ShowLeaderboard(string id)
	{
		if (IsSignedIn())
		{
			gpgsm.ShowLeaderboards(id);
		}
	}

	public void ShowSavedGames()
	{
		if (IsSignedIn())
		{
			gpgsm.ShowSavedGamesUI();
		}
	}

	public void SubmitScore(string id, int value)
	{
		if (!IsSignedIn() && gpgsm != null)
		{
			gpgsm.Reconnect();
		}
		if (gpgsm != null)
		{
			gpgsm.SubmitLeaderboardScore(id, value);
			lastKnownSubmittingScoreStatus = SubmittingScoreStatusKind.SUBMITTING_SCORE_SUCCEEDED;
		}
	}

	public void SubmitScoreChained(List<ScoreSubmissionData> _orderedData)
	{
		if (!IsSignedIn() && gpgsm != null)
		{
			gpgsm.Reconnect();
		}
		if (_orderedData == null || gpgsm == null)
		{
			return;
		}
		foreach (ScoreSubmissionData _orderedDatum in _orderedData)
		{
			gpgsm.SubmitLeaderboardScore(_orderedDatum.category, _orderedDatum.value);
		}
		lastKnownSubmittingScoreChainedStatus = SubmittingScoreChainedStatusKind.SUBMITTING_SCORE_CHAINED_SUCCEEDED;
	}

	public string GetSignInUID(bool IsiOSGameCentre = false, bool IsGooglePlayServices = false)
	{
		return "";
	}

	public void SubmitAchievement(string identifier, float percentComplete)
	{
		if (!IsSignedIn() && gpgsm != null)
		{
			gpgsm.Reconnect();
		}
		if (gpgsm != null)
		{
			gpgsm.SubmitAchievement(identifier);
			lastKnownSubmittingAchievementStatus = SubmittingAchievementStatusKind.SUBMITTING_ACHIEVEMENT_SUCCEEDED;
		}
	}

	public void SubmitAchievementChained(List<AchievementSubmissionData> _orderedData)
	{
		if (!IsSignedIn() && gpgsm != null)
		{
			gpgsm.Reconnect();
		}
		if (_orderedData == null || gpgsm == null)
		{
			return;
		}
		foreach (AchievementSubmissionData _orderedDatum in _orderedData)
		{
			gpgsm.SubmitAchievement(_orderedDatum.identifier);
		}
		lastKnownSubmittingAchievementChainedStatus = SubmittingAchievementChainedStatusKind.SUBMITTING_ACHIEVEMENT_CHAINED_SUCCEEDED;
	}
}
