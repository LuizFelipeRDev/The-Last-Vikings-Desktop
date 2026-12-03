using AnalyticsWrapper;
using TinyNiceVikings.Events.CurrentEvent;

namespace TinyNiceVikings.Annalytics.gpgs;

internal class Gpgs_Events
{
	internal static void StartedEvent(Player localplayer, EventHolder eventholder)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("StartedAnEvent", eventholder.GetEventID(), localplayer.Tracking.GetTotalTimesThisEventEntered(eventholder.EventUID), localplayer.Tracking.GetTotalTimesAnyEventEntered(), localplayer.Tracking.GetLandBattlesCompleted(Increment: false), localplayer.Tracking.GetSeaBattlesCompleted(Increment: false), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
	}
}
