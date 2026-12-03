using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack;

internal class AssignText
{
	private static GameObject TextCLR;

	private static bool HasBeenUpdated;

	private static string TextToDraw;

	public AssignText()
	{
		if (TextCLR == null)
		{
			TextCLR = new GameObject();
			TextCLR.scale = 3f;
			TextToDraw = Localization.GetText(1566);
		}
	}

	public void UpdateAssignText(float DeltaTime)
	{
		if (!HasBeenUpdated)
		{
			TextCLR.AlphaCycle(0.25f, 1f, 0.5f);
			TextCLR.UpdateColours(DeltaTime);
			HasBeenUpdated = true;
		}
	}

	public void DrawAssignText(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		HasBeenUpdated = false;
		TextFunctions.DrawJustifiedText(TextToDraw, TextCLR.scale, TextCLR.vLocation + Offset, TextCLR.GetColour(), TextCLR.fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
