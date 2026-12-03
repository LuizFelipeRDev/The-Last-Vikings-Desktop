using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.CustomisationScreen;

internal class SubPieceGroupPicker
{
	private List<SubPieceButton> buttons;

	private SubPieceGroupCollection currentCollection;

	private SpriteFont gameFontPointer;

	private SpringFont springFontPointer;

	private Vector2 locationOfParent;

	private SubPieceType currentSubPiecePicked = SubPieceType.HAIR;

	public Vector2 vLocation;

	public SubPieceGroupPicker(SpriteFont spriteFont, Vector2 locationOfParent)
		: this(spriteFont, null, locationOfParent)
	{
	}

	public SubPieceGroupPicker(SpringFont springFont, Vector2 locationOfParent)
		: this(null, springFont, locationOfParent)
	{
	}

	private SubPieceGroupPicker(SpriteFont spriteFont, SpringFont springFont, Vector2 locationOfParent)
	{
		if (spriteFont != null)
		{
			gameFontPointer = spriteFont;
		}
		else
		{
			springFontPointer = springFont;
		}
		currentCollection = new SubPieceGroupCollection(RootPieceType.HEAD);
		ChangeButtons();
		RepositionButtons(locationOfParent);
		currentSubPiecePicked = SubPieceType.HAT;
		SetButtonToSelected(0);
		CustomisationScreenMasterManager.eventManager.RegisterSubscriber(OnNewEvent);
	}

	private void ChangeCollection(RootPieceType mainTypePicked)
	{
		currentCollection.ChangeCollection(mainTypePicked);
		ChangeButtons();
	}

	private void ChangeButtons()
	{
		buttons = new List<SubPieceButton>();
		for (int i = 0; i < currentCollection.Count; i++)
		{
			buttons.Add(new SubPieceButton(GetButtonResultForThisPieceType(currentCollection.pieceTypes[i]), gameFontPointer, springFontPointer, GetStringForThisPieceTypeForButtons(currentCollection.pieceTypes[i]), 4f, CustomisationDrawRectData.subPieceButtonMiddleScale, Vector2.Zero, CustomisationScreenMasterManager.buttonBorderThickness, Color.DimGray.ToVector3(), CustomisationScreenMasterManager.frameColour, CustomisationScreenMasterManager.textColour));
		}
		RepositionButtons(locationOfParent);
	}

	private void RepositionButtons(Vector2 parentLocation)
	{
		if (buttons != null && buttons.Count > 0)
		{
			buttons[0].buttonFrame.middlePiece.vLocation = parentLocation + new Vector2(0f, -128f);
			for (int i = 1; i < buttons.Count; i++)
			{
				buttons[i].buttonFrame.middlePiece.vLocation = buttons[i - 1].buttonFrame.middlePiece.vLocation + new Vector2(0f, buttons[i].buttonFrame.TotalHeight + 10f);
			}
		}
	}

	private void SetButtonToSelected(int index)
	{
		if (buttons != null)
		{
			for (int i = 0; i < buttons.Count; i++)
			{
				buttons[i].buttonFrame.middlePiece.SetAllColours((float)(int)Color.DimGray.R / 255f, (float)(int)Color.DimGray.G / 255f, (float)(int)Color.DimGray.B / 255f);
			}
			if (index != -1)
			{
				buttons[index].buttonFrame.middlePiece.SetAllColours(CustomisationScreenMasterManager.mainColour.X, CustomisationScreenMasterManager.mainColour.Y, CustomisationScreenMasterManager.mainColour.Z);
			}
		}
	}

	private void OnNewEvent(EventType eventType, object data)
	{
		if (eventType == EventType.MAIN_PIECE_TAPPED)
		{
			ChangeCollection((RootPieceType)data);
		}
		else
		{
			_ = 4;
		}
	}

	private void NewSubpiecePicked(SubPieceType pieceType)
	{
		if (pieceType != currentSubPiecePicked)
		{
			currentSubPiecePicked = pieceType;
			CustomisationScreenMasterManager.eventManager.FireNewEvent(EventType.SUB_PIECE_TAPPED, pieceType);
		}
	}

	public void UpdateSubPieceGroupPicker(float deltaTime, TouchInput touchInput, Vector2 parentLocation)
	{
		locationOfParent = parentLocation;
		bool _didPlayerPressButtonThisFrame = false;
		if (buttons == null || buttons.Count <= 0)
		{
			return;
		}
		RepositionButtons(vLocation);
		for (int i = 0; i < buttons.Count; i++)
		{
			buttons[i].OnUpdate(touchInput, deltaTime, out _didPlayerPressButtonThisFrame, Vector2.Zero);
			if (_didPlayerPressButtonThisFrame)
			{
				NewSubpiecePicked(currentCollection.pieceTypes[i]);
				SetButtonToSelected(i);
			}
		}
	}

	public void DrawSubPieceGroupPicker(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D HUDCommon, SpriteFont spriteFont, Vector2 offset, SpringFont springFont)
	{
		if (buttons == null || buttons.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < buttons.Count; i++)
		{
			if (spriteFont != null)
			{
				buttons[i].OnDraw(pointspritebatch, SpriteSheet, HUDCommon, spriteFont, offset, null);
			}
			else
			{
				buttons[i].OnDraw(pointspritebatch, SpriteSheet, HUDCommon, null, offset, springFont);
			}
		}
	}

	private SubPieceResult GetButtonResultForThisPieceType(SubPieceType pieceType)
	{
		SubPieceResult result = null;
		switch (pieceType)
		{
		case SubPieceType.FULL:
			result = new SubPieceResult(SubPieceResult.CustomisationButtonResultType.Full);
			break;
		case SubPieceType.PANTS:
			result = new SubPieceResult(SubPieceResult.CustomisationButtonResultType.Pants);
			break;
		case SubPieceType.SKIRT:
			result = new SubPieceResult(SubPieceResult.CustomisationButtonResultType.Skirt);
			break;
		case SubPieceType.SHIRT:
			result = new SubPieceResult(SubPieceResult.CustomisationButtonResultType.Shirt);
			break;
		case SubPieceType.HAT:
			result = new SubPieceResult(SubPieceResult.CustomisationButtonResultType.Hat);
			break;
		case SubPieceType.HAIR:
			result = new SubPieceResult(SubPieceResult.CustomisationButtonResultType.Hair);
			break;
		}
		return result;
	}

	internal static string GetStringForThisPieceTypeForButtons(SubPieceType pieceType)
	{
		string result = "";
		switch (pieceType)
		{
		case SubPieceType.FULL:
			result = "FULL";
			break;
		case SubPieceType.PANTS:
			result = "PANTS";
			break;
		case SubPieceType.SKIRT:
			result = "SKIRT";
			break;
		case SubPieceType.SHIRT:
			result = "SHIRT";
			break;
		case SubPieceType.HAT:
			result = "HAT";
			break;
		case SubPieceType.HAIR:
			result = "HAIR";
			break;
		}
		return result;
	}
}
