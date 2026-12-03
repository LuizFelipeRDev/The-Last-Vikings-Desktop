using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.Cutscenes;

public class CutsceneCueSheet
{
	private List<BaseEvent> events;

	private bool cuesheetEnded;

	public List<BaseEvent> EventList => events;

	public CutsceneCueSheet(List<BaseEvent> _events)
	{
		events = new List<BaseEvent>();
		foreach (BaseEvent _event in _events)
		{
			_event.eventStartHandler = (EventDelegates.OnEventStarted)Delegate.Combine(_event.eventStartHandler, new EventDelegates.OnEventStarted(EventStartedCallback));
			_event.eventEndHandler = (EventDelegates.OnEventEnded)Delegate.Combine(_event.eventEndHandler, new EventDelegates.OnEventEnded(EventEndedCallback));
			_event.eventInterruptHandler = (EventDelegates.OnEventInterrupted)Delegate.Combine(_event.eventInterruptHandler, new EventDelegates.OnEventInterrupted(EventInterruptedCallback));
			events.Add(_event);
		}
	}

	public CutsceneCueSheet()
	{
		events = new List<BaseEvent>();
	}

	public void TryAdvanceCutscene()
	{
		throw new NotImplementedException();
	}

	public void AddEvent(BaseEvent _newEvent)
	{
		_newEvent.eventStartHandler = (EventDelegates.OnEventStarted)Delegate.Combine(_newEvent.eventStartHandler, new EventDelegates.OnEventStarted(EventStartedCallback));
		_newEvent.eventEndHandler = (EventDelegates.OnEventEnded)Delegate.Combine(_newEvent.eventEndHandler, new EventDelegates.OnEventEnded(EventEndedCallback));
		_newEvent.eventInterruptHandler = (EventDelegates.OnEventInterrupted)Delegate.Combine(_newEvent.eventInterruptHandler, new EventDelegates.OnEventInterrupted(EventInterruptedCallback));
		events.Add(_newEvent);
	}

	public void EventStartedCallback(BaseEvent _event)
	{
	}

	public void EventEndedCallback(BaseEvent _event)
	{
		if (_event.eventData.isLastEvent)
		{
			cuesheetEnded = true;
		}
		else if (!_event.eventData.eventInterrupted)
		{
			events.First((BaseEvent BaseEvent) => !BaseEvent.eventData.startEvent).PlayEvent();
		}
	}

	public void EventInterruptedCallback(BaseEvent _event)
	{
		if (!_event.eventData.isLastEvent)
		{
			events.First((BaseEvent BaseEvent) => !BaseEvent.eventData.startEvent).PlayEvent();
		}
	}

	public void StartCuesheetAtEvent(int _eventIndex)
	{
		if (_eventIndex < events.Count)
		{
			events[events.Count - 1].SetAsLastEvent();
			events[_eventIndex].PlayEvent();
		}
	}

	public bool UpdateCueSheet(float DeltaTime, TouchInput touchInput)
	{
		for (int i = 0; i < events.Count; i++)
		{
			events[i].UpdateEvent(DeltaTime, touchInput);
		}
		return cuesheetEnded;
	}

	public void DrawCueSheet(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D fullCharacterSheet, Texture2D characterPiecesSheet, Texture2D HUDSheet, SpriteFont gameFont, Vector2 offset)
	{
		DrawCueSheet(spriteBatch, spriteSheet, fullCharacterSheet, characterPiecesSheet, HUDSheet, gameFont, offset, null);
	}

	public void DrawCueSheet(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D fullCharacterSheet, Texture2D characterPiecesSheet, Texture2D HUDSheet, SpringFont springFont, Vector2 offset)
	{
		DrawCueSheet(spriteBatch, spriteSheet, fullCharacterSheet, characterPiecesSheet, HUDSheet, null, offset, springFont);
	}

	private void DrawCueSheet(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D fullCharacterSheet, Texture2D characterPiecesSheet, Texture2D HUDSheet, SpriteFont gameFont, Vector2 offset, SpringFont springFont = null)
	{
		if (gameFont != null)
		{
			foreach (BaseEvent @event in events)
			{
				@event.DrawEvent(spriteBatch, spriteSheet, fullCharacterSheet, characterPiecesSheet, HUDSheet, gameFont, offset);
			}
			return;
		}
		if (springFont == null)
		{
			return;
		}
		foreach (BaseEvent event2 in events)
		{
			event2.DrawEvent(spriteBatch, spriteSheet, fullCharacterSheet, characterPiecesSheet, HUDSheet, springFont, offset);
		}
	}

	public void DrawCueSheet(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset)
	{
		DrawCueSheet(spriteBatchList, textureList, spriteFontList, offset, null);
	}

	public void DrawCueSheet(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpringFont> springFontList, Vector2 offset)
	{
		DrawCueSheet(spriteBatchList, textureList, null, offset, springFontList);
	}

	private void DrawCueSheet(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset, List<SpringFont> springFontList = null)
	{
		if (spriteFontList != null)
		{
			foreach (BaseEvent @event in events)
			{
				@event.DrawEvent(spriteBatchList, textureList, spriteFontList, offset);
			}
			return;
		}
		if (springFontList == null)
		{
			return;
		}
		foreach (BaseEvent event2 in events)
		{
			event2.DrawEvent(spriteBatchList, textureList, springFontList, offset);
		}
	}
}
