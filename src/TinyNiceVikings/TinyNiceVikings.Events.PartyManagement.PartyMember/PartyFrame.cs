using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.PartyManagement.PartyMember;

internal class PartyFrame : GameObject
{
	private Vector2 vScale;

	public PartyFrame(bool IsLocalPlayer, bool IsEmpty)
	{
		DrawRect = Game1.WHitePixelRect;
		vScale = new Vector2(300f, 80f);
		SetDrawOriginToCentre();
		if (IsLocalPlayer)
		{
			SetAllColours(ColourData.DarkGreen);
		}
		if (IsEmpty)
		{
			SetAlpha(0.4f);
		}
	}

	public bool UpdateClanFrame(Player player, Vector2 Offset)
	{
		bool result = false;
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Offset, 1f, vScale.X, vScale.Y, player.player.touchinput.MultiTouchTapArray[0]);
		}
		return result;
	}

	public void DrawClanFrame(SpriteBatch pointspritebatch, Vector2 Location)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Location, vScale);
	}
}
