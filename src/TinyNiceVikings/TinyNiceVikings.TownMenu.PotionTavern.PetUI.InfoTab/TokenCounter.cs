using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;

namespace TinyNiceVikings.TownMenu.PotionTavern.PetUI.InfoTab;

internal class TokenCounter : GameObject
{
	private GameObject TextClrItem;

	private int Tokens;

	private string StringToDraw;

	private PETTYPE pettype;

	public TokenCounter(PETTYPE _pettype, Player player)
	{
		TextClrItem = new GameObject();
		pettype = _pettype;
		bActive = false;
		if (pettype != PETTYPE.None)
		{
			DrawRect = PetData.GetPetTokenRectangle(pettype);
			scale = 2f;
			SetDrawOriginToPoint(DrawOriginPosition.CentreLeft);
			TextClrItem = new GameObject();
			bActive = true;
			SetTokenText(player);
			if (player.petinventory.petstatuses[(int)pettype].IsAtMaxLevel())
			{
				bActive = false;
			}
		}
		vLocation = new Vector2(15f, 130f * Sengine.ScreenRatioUpwardsMultiplier.Y + 40f);
		DrawOrigin.Y -= 5f;
		TextClrItem.vLocation = new Vector2(100f, vLocation.Y);
	}

	private void SetTokenText(Player player)
	{
		Tokens = player.petinventory.petstatuses[(int)pettype].GetTokens(QuickGet: true);
		StringToDraw = "x " + Tokens;
		if (Tokens > 0)
		{
			TextClrItem.SetAllColours(ColourData.GreyBrownTextColour);
		}
		else
		{
			TextClrItem.SetAllColours(ColourData.MainRed);
		}
	}

	public void DrawTokenCounter(Vector2 Offset, SpriteBatch poinstpspritebatch)
	{
		if (bActive)
		{
			Draw(poinstpspritebatch, AssetContainer.UISheet, Offset);
			TextFunctions.DrawTextWithDropShadow(StringToDraw, AssetContainer.TextScaleFour, TextClrItem.vLocation + Offset, TextClrItem.GetColour(), 1f, AssetContainer.RevisedPixelFont, poinstpspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
	}
}
