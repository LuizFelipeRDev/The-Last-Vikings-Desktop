using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Component;
using SEngine;

namespace PixelCharacter;

public class ComponentCharacter : Character
{
	public List<IComponent> components;

	public ComponentCharacter(Rectangle baseRectangle, Random rnd, float _scale, float _WalkSpeed = 25f, float FrameRateMultiPlier = 1f, bool _WorldOffsetDraw = false, int Frames = 4, float FrameRate = 0.08f, CharacterPiecesBaseData[] characterbasearray = null)
		: base(baseRectangle, rnd, _scale, _WalkSpeed, FrameRateMultiPlier, _WorldOffsetDraw, Frames, FrameRate, characterbasearray)
	{
		components = new List<IComponent>();
		InitComponents();
	}

	public List<CharacterPiecesBaseData> PiecesAsBaseData()
	{
		List<CharacterPiecesBaseData> list = new List<CharacterPiecesBaseData>();
		foreach (CharacterPiece characterPiece in CharacterPieces)
		{
			list.Add(characterPiece.cosPiece);
		}
		return list;
	}

	public void SetUpCharacterPieces()
	{
		List<CharacterPiecesBaseData> list = new List<CharacterPiecesBaseData>();
		foreach (CharacterPiece characterPiece in CharacterPieces)
		{
			list.Add(characterPiece.cosPiece);
		}
		SetUpCharacterPieces(list.ToArray(), scale, 5, 1f, 0.08f, new Random());
	}

	public override void SetTextureToUse(Texture2D textureToUse)
	{
		base.SetTextureToUse(textureToUse);
	}

	public void AddAndInitialiseComponent(IComponent newComponent, object componentInitialiseParam)
	{
		if (components != null)
		{
			components.Add(newComponent);
			components[components.Count - 1].Initialise(componentInitialiseParam);
		}
		else
		{
			components = new List<IComponent>();
			components.Add(newComponent);
			components[0].Initialise(componentInitialiseParam);
		}
	}

	private void InitComponents()
	{
		List<char> list = new List<char>();
		if (CharacterPieces != null)
		{
			foreach (CharacterPiece characterPiece in CharacterPieces)
			{
				foreach (char component in characterPiece.nodeData.components)
				{
					if (!list.Contains(component))
					{
						try
						{
							components.Add(ComponentSelector.GetComponent(component));
							list.Add(component);
						}
						catch
						{
							throw new Exception("No component definition found!");
						}
					}
				}
			}
		}
		for (int i = 0; i < components.Count; i++)
		{
			if (components[i].GetType() == typeof(SkinColourComponent))
			{
				components[i].Initialise(RACE.EURASIAN);
				SkinColourComponent skinColourComponent = (SkinColourComponent)components[i];
				skinColourComponent.FixSkinColour(this);
				SetUpCharacterPieces();
			}
		}
	}

	public void UpdateComponentCharacter(float DeltaTime)
	{
		base.UpdateCharacter(DeltaTime);
		foreach (IComponent component in components)
		{
			component.Update(DeltaTime, this);
		}
	}

	public override void UpdateCharacter(float DeltaTime)
	{
		base.UpdateCharacter(DeltaTime);
		foreach (IComponent component in components)
		{
			component.Update(DeltaTime, this);
		}
	}

	public void DrawComponentCharacter(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, SpriteFont GameFont)
	{
		DrawCharacter(pointspritebatch, CostumeSheet, Vector2.Zero, _isDrawingBaseObject: false);
		foreach (IComponent component in components)
		{
			component.Draw(pointspritebatch, CostumeSheet, GameFont);
		}
	}

	public void DrawComponentCharacter(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, SpriteFont GameFont, Vector2 offset)
	{
		DrawCharacter(pointspritebatch, CostumeSheet, offset);
		Vector2 vector = vLocation + offset;
		if (WillWorldOffsetDraw)
		{
			foreach (IComponent component in components)
			{
				component.Draw(pointspritebatch, CostumeSheet, GameFont, RenderMath.TranslateWorldSpaceToScreenSpace(vLocation + offset), vLocation + offset);
			}
			return;
		}
		foreach (IComponent component2 in components)
		{
			component2.Draw(pointspritebatch, CostumeSheet, GameFont, vLocation + offset, RenderMath.TranslateScreenSpaceToWorldSpace(vLocation + offset));
		}
	}

	public void DrawComponentCharacter(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, SpringFont springFont)
	{
		DrawCharacter(pointspritebatch, CostumeSheet, Vector2.Zero, _isDrawingBaseObject: false);
		foreach (IComponent component in components)
		{
			component.Draw(pointspritebatch, CostumeSheet, springFont);
		}
	}

	public void DrawComponentCharacter(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, SpringFont GameFont, Vector2 offset)
	{
		DrawCharacter(pointspritebatch, CostumeSheet, offset);
		Vector2 vector = vLocation + offset;
		if (WillWorldOffsetDraw)
		{
			foreach (IComponent component in components)
			{
				component.Draw(pointspritebatch, CostumeSheet, GameFont, RenderMath.TranslateWorldSpaceToScreenSpace(vLocation + offset), vLocation + offset);
			}
			return;
		}
		foreach (IComponent component2 in components)
		{
			component2.Draw(pointspritebatch, CostumeSheet, GameFont, vLocation + offset, RenderMath.TranslateScreenSpaceToWorldSpace(vLocation + offset));
		}
	}

	public override void DrawCharacter(SpriteBatch pointspritebatch, Texture2D CostumeSheet, Texture2D ExtraTexture, Vector2 Offset_NoEffectOnWorldOffset, bool _isDrawingBaseObject = true, bool _isUsingScreenReductionMultiplier = true)
	{
		base.DrawCharacter(pointspritebatch, CostumeSheet, ExtraTexture, Offset_NoEffectOnWorldOffset, _isDrawingBaseObject, _isUsingScreenReductionMultiplier);
	}

	public override void DrawCharacter(SpriteBatch pointspritebatch, Texture2D CostumeSheet, Vector2 Offset_NoEffectOnWorldOffset, bool _isDrawingBaseObject = true, bool _isUsingScreenReductionMultiplier = true, bool WorldOffsetDistanceDrawXOnly = false, bool WorldOffsetDistanceDrawYOnly = true)
	{
		base.DrawCharacter(pointspritebatch, CostumeSheet, Offset_NoEffectOnWorldOffset, _isDrawingBaseObject, _isUsingScreenReductionMultiplier);
	}

	public override void DrawCharacterWithInternalTexturePointer(SpriteBatch pointspritebatch, SpriteFont GameFont, Vector2 Offset_NoEffectOnWorldOffset, bool _isDrawingBaseObject = true, bool _isUsingScreenReductionMultiplier = true)
	{
		base.DrawCharacterWithInternalTexturePointer(pointspritebatch, GameFont, Offset_NoEffectOnWorldOffset, _isDrawingBaseObject, _isUsingScreenReductionMultiplier);
		Vector2 vector = vLocation + Offset_NoEffectOnWorldOffset;
		if (WillWorldOffsetDraw)
		{
			foreach (IComponent component in components)
			{
				component.DrawComponentWithInternalTexture(pointspritebatch, GameFont, RenderMath.TranslateWorldSpaceToScreenSpace(vLocation + Offset_NoEffectOnWorldOffset), vLocation + Offset_NoEffectOnWorldOffset);
			}
			return;
		}
		foreach (IComponent component2 in components)
		{
			component2.DrawComponentWithInternalTexture(pointspritebatch, GameFont, vLocation + Offset_NoEffectOnWorldOffset, RenderMath.TranslateScreenSpaceToWorldSpace(vLocation + Offset_NoEffectOnWorldOffset));
		}
	}

	public override void DrawCharacterWithInternalTexturePointer(SpriteBatch pointspritebatch, Vector2 Offset_NoEffectOnWorldOffset, bool _isDrawingBaseObject = true, bool _isUsingScreenReductionMultiplier = true)
	{
		base.DrawCharacterWithInternalTexturePointer(pointspritebatch, Offset_NoEffectOnWorldOffset, _isDrawingBaseObject, _isUsingScreenReductionMultiplier);
		Vector2 vector = vLocation + Offset_NoEffectOnWorldOffset;
		if (WillWorldOffsetDraw)
		{
			foreach (IComponent component in components)
			{
				component.DrawComponentWithInternalTexture(pointspritebatch, RenderMath.TranslateWorldSpaceToScreenSpace(vLocation + Offset_NoEffectOnWorldOffset), vLocation + Offset_NoEffectOnWorldOffset);
			}
			return;
		}
		foreach (IComponent component2 in components)
		{
			component2.DrawComponentWithInternalTexture(pointspritebatch, vLocation + Offset_NoEffectOnWorldOffset, RenderMath.TranslateScreenSpaceToWorldSpace(vLocation + Offset_NoEffectOnWorldOffset));
		}
	}
}
