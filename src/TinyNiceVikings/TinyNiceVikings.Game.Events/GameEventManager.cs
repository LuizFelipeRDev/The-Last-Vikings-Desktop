using System.Collections.Generic;

namespace TinyNiceVikings.Game.Events;

internal sealed class GameEventManager
{
	private static List<GameEvent> lEvents = null;

	private static Dictionary<uint, List<GAMEEVENT_CALLBACK>> dEventToCallbacks = null;

	public static void Init()
	{
		lEvents = new List<GameEvent>();
		dEventToCallbacks = new Dictionary<uint, List<GAMEEVENT_CALLBACK>>();
	}

	public static void Subscribe(uint evt, GAMEEVENT_CALLBACK callback)
	{
		if (lEvents == null)
		{
			Init();
		}
		if (!dEventToCallbacks.ContainsKey(evt))
		{
			dEventToCallbacks.Add(evt, new List<GAMEEVENT_CALLBACK>());
		}
		List<GAMEEVENT_CALLBACK> list = dEventToCallbacks[evt];
		if (list.IndexOf(callback) < 0)
		{
			list.Add(callback);
		}
	}

	public static void TriggerEvent(uint eventtType, object[] parameters)
	{
		if (lEvents == null)
		{
			Init();
		}
		GameEvent gameEvent = new GameEvent();
		gameEvent.eventType = eventtType;
		gameEvent.parameters = parameters;
		lEvents.Add(gameEvent);
	}

	public static void Update()
	{
		if (lEvents == null)
		{
			Init();
		}
		int num = 0;
		do
		{
			num = lEvents.Count;
			for (int i = 0; i < num; i++)
			{
				GameEvent gameEvent = lEvents[i];
				if (!dEventToCallbacks.ContainsKey(gameEvent.eventType))
				{
					continue;
				}
				List<GAMEEVENT_CALLBACK> list = dEventToCallbacks[gameEvent.eventType];
				if (list == null || list.Count == 0)
				{
					continue;
				}
				foreach (GAMEEVENT_CALLBACK item in list)
				{
					item(gameEvent.eventType, gameEvent.parameters);
				}
			}
			lEvents.Clear();
		}
		while (num != 0);
	}
}
