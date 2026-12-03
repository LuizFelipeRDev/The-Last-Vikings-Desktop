using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;

namespace TinyNiceVikings.LandBattles.Mounts;

internal class CharacterAtachments
{
	public Character MobGuyRef;

	private Mount mount;

	private Vector2 OriginalOffset;

	private bool HasMount;

	public CharacterAtachments(Character MobGuy)
	{
		MobGuyRef = MobGuy;
		HasMount = false;
		if (GameFlags.IsEaster)
		{
			HasMount = Game1.Rnd.Next(0, 2) == 0;
		}
		if (HasMount)
		{
			mount = new Mount();
		}
	}

	public void UpdateCharacterAtachments(float DeltaTime, bool IsWalking)
	{
		if (HasMount)
		{
			mount.UpdateMount(DeltaTime, IsWalking);
		}
	}

	public void GetOffset(ref Vector2 Offset)
	{
		if (HasMount)
		{
			OriginalOffset = Offset;
			Offset += mount.OffsetRider;
		}
	}

	public void DrawCharacterAtachments(SpriteBatch spritebatch, Vector2 Offset)
	{
		if (HasMount)
		{
			mount.DrawMount(Offset + OriginalOffset, spritebatch);
		}
	}
}
