using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PixelCharacter;

public class Human : Character
{
	private Color skinColour;

	private string race;

	private string name;

	public int baseSkinColourIndex;

	public CharacterProfile profile;

	public Human(Rectangle baseRectangle, Random rnd, float _scale, float _WalkSpeed = 25f, float FrameRateMultiPlier = 1f, bool _WorldOffsetDraw = false, int Frames = 4, float FrameRate = 0.08f, CharacterPiecesBaseData[] characterbasearray = null)
		: base(baseRectangle, rnd, _scale, _WalkSpeed = 25f, FrameRateMultiPlier = 1f, _WorldOffsetDraw = false, Frames = 4, FrameRate = 0.08f, characterbasearray)
	{
		profile = new CharacterProfile();
	}

	public void SetHumanTraits(Color _skinColour, string _race, string _name, int skinColourIndex)
	{
		skinColour = _skinColour;
		race = _race;
		name = _name;
		baseSkinColourIndex = skinColourIndex;
	}

	public void SetOutfit(List<CostumePiece> _pieces)
	{
		profile.UpdateProfileOutfit(_pieces);
	}

	public void UpdateHuman(float DeltaTime)
	{
		base.UpdateCharacter(DeltaTime);
	}

	public void DrawHuman(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, SpriteFont GameFont)
	{
		base.DrawCharacter(pointspritebatch, CostumeSheet, Vector2.Zero);
	}
}
