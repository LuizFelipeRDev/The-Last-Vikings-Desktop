using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;

namespace TinyNiceVikings.TownMenu.PotionTavern.PetUI.InfoTab;

internal class ParagraphTextManager
{
	public ParagraphTeletext paragraph;

	private Vector2 Pos;

	private bool Active;

	private bool IsPremiumPet;

	private bool IsEventOrPremiumPet;

	private int tokensheldforthispet;

	public ParagraphTextManager(PETTYPE pettype, Player player, PetPanelStatues petpanelstate, bool TokensAreDrawing)
	{
		string text = "";
		IsPremiumPet = PetData.IsThisPetAPremiumPet(pettype);
		IsEventOrPremiumPet = PetData.IsThisPetAnEvent_OrPremiumPet(pettype);
		if (pettype != PETTYPE.None)
		{
			tokensheldforthispet = player.petinventory.petstatuses[(int)pettype].GetTokens(QuickGet: true);
		}
		if (petpanelstate == PetPanelStatues.NothingSelected)
		{
			Active = false;
		}
		else
		{
			Active = true;
			if (petpanelstate == PetPanelStatues.UnlockedPetSelected)
			{
				text += PetData.GetPetNameToString(pettype);
				text += "~";
				PetPowerPack petPower = PetData.GetPetPower(pettype, player.petinventory.petstatuses[(int)pettype].GetEXPLevel(), player);
				text = text + Localization.GetText(719) + ": " + (int)(petPower.Damage * 10f);
				text += "~";
				string text2 = text;
				string text3 = Localization.GetText(1596);
				int ammoCapcity = petPower.AmmoCapcity;
				text = text2 + text3 + ": " + ammoCapcity;
				text += "~";
				text = text + Localization.GetText(1597) + ": " + (float)(int)(petPower.ReleoadTime * 10f) * 0.1f;
				text += "~";
				text = text + Localization.GetText(1598) + ": " + (float)(int)(petPower.RateOfFire * 10f) * 0.1f;
				text += "~";
				if (player.petinventory.petstatuses[(int)pettype].IsAtMaxLevel())
				{
					text += Localization.GetText(1599);
				}
				else
				{
					int tokns = PetData.GetTokns(player.petinventory.petstatuses[(int)pettype].GetEXPLevel());
					text += string.Format(Localization.GetText(1600), tokns);
				}
			}
			else
			{
				if (IsEventOrPremiumPet)
				{
					if (IsPremiumPet)
					{
						text += Localization.GetText(1602);
						text += "~";
					}
					else
					{
						if (player.checkInSystem.GetSubscription())
						{
							text += "EVENT PET, YOUR SUBSCRIPTION IS ACTIVE, SO TOKENS FOR THIS PET CAN BE EARNED.";
							text += "~";
						}
						else
						{
							text += Localization.GetText(1604);
						}
						text += "~";
					}
				}
				else if (tokensheldforthispet == 0)
				{
					text += Localization.GetText(1605);
				}
				if (!IsPremiumPet)
				{
					int tokns2 = PetData.GetTokns(0);
					text += string.Format(Localization.GetText(1606), tokns2 - tokensheldforthispet);
				}
			}
		}
		if (Active)
		{
			paragraph = new ParagraphTeletext(DrawWithaFrame: false);
			paragraph.SetUpParagraph(new Vector2(0f, 80f), 0f, AssetContainer.RevisedPixelFont, 4f * Sengine.UltraWideSreenDownardsMultiplier, text, "XXXXXXXXXX", drawWithFrame: false);
			paragraph.AutoCompleteParagraph();
			paragraph.linemaker.SetAllColours(new Vector3(0.8f, 0.8f, 0.5f));
			float num = 85f;
			if (TokensAreDrawing)
			{
				num = 150f;
			}
			Pos = new Vector2(10f, num * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
	}

	public void DrawParagraphTextManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Active)
		{
			paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset + Pos);
		}
	}
}
