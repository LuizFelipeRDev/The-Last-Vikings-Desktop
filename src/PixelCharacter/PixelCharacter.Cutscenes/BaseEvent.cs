using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.Cutscenes;

public abstract class BaseEvent : IDisposable
{
	public EventPlayData eventData = new EventPlayData();

	public byte spriteBatchToUse;

	public byte textureToUse;

	public byte fontToUse;

	public EventDelegates.OnEventStarted eventStartHandler;

	public EventDelegates.OnEventEnded eventEndHandler;

	public EventDelegates.OnEventInterrupted eventInterruptHandler;

	public BaseEvent()
	{
		eventData = new EventPlayData();
	}

	public void SetRenderData(byte spriteBatchIndex, byte textureIndex, byte spriteFontIndex)
	{
		spriteBatchToUse = spriteBatchIndex;
		textureToUse = textureIndex;
		fontToUse = spriteFontIndex;
	}

	public virtual void SkipEvent()
	{
		throw new NotImplementedException();
	}

	public virtual void PlayEvent()
	{
		eventData.startEvent = true;
		if (eventStartHandler != null)
		{
			eventStartHandler(this);
		}
	}

	public virtual void InterruptEvent()
	{
		eventData.eventInterrupted = true;
		if (eventInterruptHandler != null)
		{
			eventInterruptHandler(this);
		}
	}

	public virtual void EndEvent()
	{
		eventData.eventFinished = true;
		if (eventEndHandler != null)
		{
			eventEndHandler(this);
		}
		Dispose();
	}

	public virtual void SetAsLastEvent()
	{
		eventData.isLastEvent = true;
	}

	public void Dispose()
	{
		eventStartHandler = null;
		eventEndHandler = null;
		eventInterruptHandler = null;
	}

	public virtual void UpdateEvent(float DeltaTime, TouchInput touchInput)
	{
		if (eventData.interruptDelay != -1f && eventData.startEvent && !eventData.eventFinished && eventData.canInterrupt && !eventData.eventInterrupted)
		{
			eventData.interruptTimer += DeltaTime;
			if (eventData.interruptTimer > eventData.interruptDelay)
			{
				InterruptEvent();
			}
		}
	}

	public virtual void DrawEvent(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D fullCharacterSheet, Texture2D characterPiecesSheet, Texture2D HUDSheet, SpriteFont gameFont, Vector2 offset)
	{
	}

	public virtual void DrawEvent(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset)
	{
	}

	public virtual void DrawEvent(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D fullCharacterSheet, Texture2D characterPiecesSheet, Texture2D HUDSheet, SpringFont gameFont, Vector2 offset)
	{
	}

	public virtual void DrawEvent(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpringFont> spriteFontList, Vector2 offset)
	{
	}
}
