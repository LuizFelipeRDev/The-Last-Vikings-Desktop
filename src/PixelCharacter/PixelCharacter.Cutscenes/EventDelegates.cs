namespace PixelCharacter.Cutscenes;

public static class EventDelegates
{
	public delegate void OnEventEnded(BaseEvent _event);

	public delegate void OnEventStarted(BaseEvent _event);

	public delegate void OnEventInterrupted(BaseEvent _event);
}
