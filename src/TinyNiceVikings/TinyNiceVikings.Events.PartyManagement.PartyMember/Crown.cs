using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.PartyManagement.PartyMember;

internal class Crown : GameObject
{
	public Crown()
	{
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		scale = 3f;
		SetAllColours(ColourData.GoldTextColour);
		vLocation = new Vector2(-150f, 0f);
	}

	public void UpdateCrown()
	{
	}

	public void DrawCrown(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset);
	}
}
