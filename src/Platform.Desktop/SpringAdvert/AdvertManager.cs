using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace SpringAdvert;

/// <summary>
/// Desktop advert manager. Advertising SDKs are Android-only, so every call is
/// a safe no-op and no rewarded ads are ever available.
/// </summary>
public static class AdvertManager
{
	private static float mediaplayerVolumeBeforeAd;

	private static float soundeffectVolumeBeforeAd;

	public static void Initialize(object inMainActivity, string inappkey) { }

	public static void OnAppResume() { }

	public static void OnAppPause() { }

	public static void OnAppDestroy() { }

	public static bool IsInitialized() => true;

	public static void Enable() { }

	public static void Disable() { }

	public static void EnableAutoFetch() { }

	public static void DisableAutoFetch() { }

	public static AdvertResult GetAdvertResult(bool ConsumeIfCompletedSuccessfully = false) => AdvertResult.None;

	public static void Update() { }

	public static bool ThereAreVideoAdsToShow() => false;

	public static bool IsVideoAdPlaying() => false;

	public static void FetchInterstitials() { }

	public static bool IsCheckingForAvailableAds() => false;

	public static void FetchVideoAds() { }

	public static void PlayVideoAd() { }

	public static bool HasUserEarnedReward() => false;

	public static bool ThereAreInterstitialAdsToShow() => false;

	public static void ShowInterstitialAdvert() { }

	public static AdvertResult GetInterstitialResult() => AdvertResult.None;

	public static void MuteGame()
	{
		mediaplayerVolumeBeforeAd = MediaPlayer.Volume;
		soundeffectVolumeBeforeAd = SoundEffect.MasterVolume;
		MediaPlayer.Volume = 0f;
		SoundEffect.MasterVolume = 0f;
	}

	public static void RestoreSoundVolume()
	{
		MediaPlayer.Volume = mediaplayerVolumeBeforeAd;
		SoundEffect.MasterVolume = soundeffectVolumeBeforeAd;
	}
}
