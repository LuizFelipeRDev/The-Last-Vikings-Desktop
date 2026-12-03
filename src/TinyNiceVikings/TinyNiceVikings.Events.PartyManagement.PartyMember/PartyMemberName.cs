using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.PartyManagement.PartyMember;

internal class PartyMemberName : GameObject
{
	private string Name;

	public PartyMemberName(bool IsPlayer, string _Name, bool IsEmpty)
	{
		Name = _Name;
		if (IsPlayer)
		{
			SetAllColours(ColourData.MainGreen);
		}
		scale = AssetContainer.TextScaleFour;
		vLocation.X = -150f;
		vLocation.Y = -16f;
	}

	public void DrawPartyMemberName(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawTextWithDropShadow(Name, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
