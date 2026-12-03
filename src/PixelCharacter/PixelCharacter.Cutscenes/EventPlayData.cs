namespace PixelCharacter.Cutscenes;

public class EventPlayData
{
	public bool canInterrupt;

	public bool startEvent;

	public bool eventFinished;

	public bool eventInterrupted;

	public bool isLastEvent;

	public float interruptTimer;

	public float interruptDelay;

	public readonly float skipMultiplier = 5f;
}
