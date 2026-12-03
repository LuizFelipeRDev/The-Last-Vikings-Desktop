using Microsoft.Xna.Framework;
using SEngine.Input;

namespace PixelCharacter.Cutscenes;

public class MoveSpawnedCharacterEvent : BaseEvent
{
	private Vector2 newLocationForChar = Vector2.Zero;

	private Character characterToMove;

	public MoveSpawnedCharacterEvent(Character _characterToMove, Vector2 endLocation, float _walkSpeedOverride, bool _useWorldOffsetDraw, bool _canInterrupt, float interruptDelay = 0f)
	{
		eventData.canInterrupt = _canInterrupt;
		eventData.interruptDelay = interruptDelay;
		characterToMove = _characterToMove;
		newLocationForChar = endLocation;
	}

	public override void EndEvent()
	{
		base.EndEvent();
	}

	public override void PlayEvent()
	{
		base.PlayEvent();
		characterToMove.TargetLocation = newLocationForChar;
		if (characterToMove.CharacterPieces == null)
		{
			return;
		}
		foreach (CharacterPiece characterPiece in characterToMove.CharacterPieces)
		{
			characterPiece.IsAnimating = characterPiece.cosPiece.isAnimated;
		}
	}

	public override void UpdateEvent(float DeltaTime, TouchInput touchInput)
	{
		base.UpdateEvent(DeltaTime, touchInput);
		if (eventData.startEvent && !eventData.eventFinished)
		{
			if (eventData.eventInterrupted)
			{
				DeltaTime *= eventData.skipMultiplier;
			}
			if (touchInput.MultiTouchTapArray[0].X > 0f && eventData.canInterrupt && !eventData.eventInterrupted)
			{
				InterruptEvent();
				touchInput.EmptyTouchInput();
			}
			characterToMove.UpdateCharacter(DeltaTime);
			if (characterToMove.vLocation == characterToMove.TargetLocation)
			{
				EndEvent();
			}
		}
	}
}
