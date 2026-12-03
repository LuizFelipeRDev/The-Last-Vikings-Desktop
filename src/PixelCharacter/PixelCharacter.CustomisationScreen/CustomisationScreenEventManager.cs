using System;

namespace PixelCharacter.CustomisationScreen;

internal class CustomisationScreenEventManager
{
	public delegate void OnCharacterCreationEvent(EventType eventType, object data);

	private OnCharacterCreationEvent subscribers;

	public void RegisterSubscriber(OnCharacterCreationEvent newSubscriber)
	{
		subscribers = (OnCharacterCreationEvent)Delegate.Combine(subscribers, newSubscriber);
	}

	public void RemoveSubscriber(OnCharacterCreationEvent subscriberToRemove)
	{
		subscribers = (OnCharacterCreationEvent)Delegate.Remove(subscribers, subscriberToRemove);
	}

	public void FireNewEvent(EventType eventType, object data)
	{
		BroadcastEvent(eventType, data);
	}

	private void BroadcastEvent(EventType eventType, object data)
	{
		subscribers?.Invoke(eventType, data);
	}
}
