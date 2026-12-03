using SEngine;

namespace PixelCharacter.Component;

public class SkinColourComponent : IComponent
{
	public static readonly char identifier = '#';

	public static readonly string tag = "skin";

	private RACE race;

	public override void Initialise(object param = null)
	{
		if (param.GetType() == typeof(RACE))
		{
			race = (RACE)param;
		}
	}

	private int GetFinalYAfterOffset(CharacterPiece _data)
	{
		return _data.DrawRect.Y + (int)race * (_data.DrawRect.Height + 1);
	}

	public void GetSkinColour(ComponentCharacter character)
	{
		for (int i = 0; i < character.CharacterPieces.Count; i++)
		{
			if (tag == character.CharacterPieces[i].nodeData.tag)
			{
				character.CharacterPieces[i].cosPiece.Drawrectangle.Y = GetFinalYAfterOffset(character.CharacterPieces[i]);
			}
		}
		for (int j = 0; j < character.CharacterPieces.Count; j++)
		{
			foreach (char component in character.CharacterPieces[j].nodeData.components)
			{
				if (component == identifier)
				{
					character.CharacterPieces[j].cosPiece.Drawrectangle.Y = GetFinalYAfterOffset(character.CharacterPieces[j]);
				}
			}
		}
	}

	public void FixSkinColour(ComponentCharacter character)
	{
		for (int i = 0; i < character.CharacterPieces.Count; i++)
		{
			if (tag == character.CharacterPieces[i].nodeData.tag)
			{
				character.CharacterPieces[i].cosPiece.Drawrectangle.Y = GetFinalYAfterOffset(character.CharacterPieces[i]);
			}
		}
		for (int j = 0; j < character.CharacterPieces.Count; j++)
		{
			foreach (char component in character.CharacterPieces[j].nodeData.components)
			{
				if (component == identifier)
				{
					character.CharacterPieces[j].cosPiece.Drawrectangle.Y = GetFinalYAfterOffset(character.CharacterPieces[j]);
				}
			}
		}
		character.SetUpCharacterPieces();
	}

	public override void Save(Writer saveWriter)
	{
		saveWriter.WriteInt("race", (int)race);
	}

	public override void Load(Reader saveReader)
	{
		int _out = 0;
		saveReader.ReadInt("race", ref _out);
	}
}
