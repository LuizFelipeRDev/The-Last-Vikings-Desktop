namespace AnalyticsWrapper;

public class GameFlags
{
	public static ServiceType CrashTacking = ServiceType.HockeyApp;

	public static ServiceType AnalyticsTracking = ServiceType.HockeyApp;

	public static string crashTrackingID;

	public static string analyticsTrackingID;

	internal static bool HasBeenInitialized = false;

	internal static bool DoNotSendEventsInDebug = true;

	public static void SetUpAnalyticsWrapper(ServiceType _CrashTacking, ServiceType _AnalyticsTracking, string _crashTrackingID = "", string _analyticsTrackingID = "", bool _DoNotSendEventsInDebug = false)
	{
		CrashTacking = _CrashTacking;
		AnalyticsTracking = _AnalyticsTracking;
		crashTrackingID = _crashTrackingID;
		analyticsTrackingID = _analyticsTrackingID;
		DoNotSendEventsInDebug = _DoNotSendEventsInDebug;
	}
}
