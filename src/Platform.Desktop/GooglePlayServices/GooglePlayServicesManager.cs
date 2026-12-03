using System.Text;

namespace GooglePlayServices;

public static class GooglePlayServicesDelegates
{
	public delegate void OnConnected(string _playerID, string _playerDisplayName);

	public delegate void OnConnectionFailed();

	public delegate void OnDisconnected();

	public delegate void OnConnectionSuspended();

	public delegate void OnDoneShowingAchievements();

	public delegate void OnDoneShowingLeaderboards();
}

/// <summary>
/// Desktop stand-in for the Google Play Games wrapper. Nothing connects, so the
/// game behaves as if Play Games is unavailable (offline profile).
/// </summary>
public class GooglePlayServicesManager
{
	public static readonly int googleApiConnectionCode = 667;

	public static readonly int googleApiAchievementCode = 41333;

	public static readonly int googleApiLeaderboardCode = 34304;

	public static readonly int googleApiSaveGamesCode = 9009;

	private static GooglePlayServicesManager m_instance;

	public static GooglePlayServicesManager instance
	{
		get
		{
			if (m_instance == null)
			{
				m_instance = new GooglePlayServicesManager(null);
			}
			return m_instance;
		}
	}

	public GooglePlayServicesDelegates.OnConnected onConnected;

	public GooglePlayServicesDelegates.OnConnectionFailed onConnectionFailed;

	public GooglePlayServicesDelegates.OnConnectionSuspended onConnectionSuspended;

	public GooglePlayServicesDelegates.OnDisconnected onDisconnected;

	public GooglePlayServicesDelegates.OnDoneShowingAchievements onDoneShowingAchievements;

	public GooglePlayServicesDelegates.OnDoneShowingLeaderboards onDoneShowingLeaderboards;

	public object saveBitmap;

	public string currentSaveName = "DefaultCurrentSaveName";

	public string currentDescription = "The Last Vikings desktop save";

	public bool hasLoadedSnapshotSuccessfully;

	public bool hasSavedSnapshotSuccessfully;

	public bool HasCancelledView;

	public bool LoadSnapshotError;

	public bool SaveSnapshotError;

	public string SnapshotErrorDescription = "Google Play Games is unavailable on this platform";

	private byte[] byteDataToBeSaved;

	public bool LoggedOutOrRefusedLogin => true;

	public bool IsConnected => false;

	public bool IsConnecting => false;

	public GooglePlayServicesManager(object mainActivity)
	{
		m_instance = this;
	}

	public string GetMostRecentlyLoadedSnapshotDataAsString()
	{
		if (byteDataToBeSaved == null || byteDataToBeSaved.Length == 0)
		{
			return string.Empty;
		}
		return Encoding.Unicode.GetString(byteDataToBeSaved);
	}

	public string GetPlayerID() => "";

	public string GetPlayerName() => "";

	public void SetDataToBeSaved(string _saveDataAsString)
	{
		byteDataToBeSaved = Encoding.Unicode.GetBytes(_saveDataAsString);
	}

	public void Connect() { }

	public void Disconnect() { }

	public void Reconnect() { }

	public void LoadEvents() { }

	public void OnActivityResult(int requestCode, int resultCode, object data) { }

	public void ShowAchievements() { }

	public void ShowLeaderboards(string id) { }

	public void ShowSavedGamesUI() { }

	public void SubmitAchievement(string id) { }

	public void SubmitEvent(string id, int amount) { }

	public void SubmitLeaderboardScore(string id, long score) { }
}
