using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;

namespace TinyNiceVikings.LandBattles.Mounts;

internal class MountManager
{
	private List<CharacterAtachments> characterattachments;

	public MountManager(List<Character> MobGuys)
	{
		characterattachments = new List<CharacterAtachments>();
		for (int i = 0; i < MobGuys.Count; i++)
		{
			characterattachments.Add(new CharacterAtachments(MobGuys[i]));
		}
	}

	public void UpdateMountManager(Character MobGuy, float DeltaTime, int ExpectedIndex)
	{
		if (characterattachments[ExpectedIndex].MobGuyRef == MobGuy)
		{
			characterattachments[ExpectedIndex].UpdateCharacterAtachments(DeltaTime, MobGuy.vLocation != MobGuy.TargetLocation);
		}
	}

	public void SetOffset(Character MobGuy, int ExpectedIndex, ref Vector2 Offset, SpriteBatch pointspritebatch)
	{
		if (characterattachments[ExpectedIndex].MobGuyRef == MobGuy)
		{
			characterattachments[ExpectedIndex].GetOffset(ref Offset);
		}
	}

	public void DrawMountManager(Character MobGuy, int ExpectedIndex, ref Vector2 Offset, SpriteBatch pointspritebatch)
	{
		if (characterattachments[ExpectedIndex].MobGuyRef == MobGuy)
		{
			characterattachments[ExpectedIndex].DrawCharacterAtachments(pointspritebatch, MobGuy.vLocation);
		}
	}
}
