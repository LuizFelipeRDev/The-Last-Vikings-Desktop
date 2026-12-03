using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

namespace TinyNiceVikings.Adverrtising.StaminaRewardScreen;

internal class StaminaRewardScreenManager
{
	private GachaRevealBG gachaBG;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private StaminaBar staminabar;

	private GameObject Textobject;

	private string TextToDraw;

	private StaminaDescrioptionPargaraph staminadescription;

	private OKBtnManger okbutton;

	private bool Exiting;

	public StaminaRewardScreenManager(Player player)
	{
		gachaBG = new GachaRevealBG(RarityDropType.Rare);
		int AmmountToGoveWithoutCap;
		int num = player.stam.AddStaminaFromAd(player, out AmmountToGoveWithoutCap);
		TextToDraw = "STAMINA BONUS!";
		staminadescription = new StaminaDescrioptionPargaraph(num, AmmountToGoveWithoutCap);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -768f, 0f, 3f);
		Offset = new Vector2(0f, lerper.Value);
		staminabar = new StaminaBar(player);
		staminabar.Location = new Vector2(512f, 400f);
		staminabar.SetForStaminaBonusScreen(num);
		Textobject = new GameObject();
		Textobject.scale = AssetContainer.TextScaleSix;
		Textobject.SetAllColours(ColourData.GoldTextColour);
		Textobject.vLocation = new Vector2(512f, 100f);
		okbutton = new OKBtnManger();
		Exiting = false;
	}

	public bool UpdateStaminaRewardScreenManager(float DeltaTime, Player player)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		staminabar.UpdateStaminaBar(DeltaTime, player);
		staminadescription.UpdateStaminaDescrioptionPargaraph(DeltaTime);
		if (okbutton.UpdateOKBtnManger(DeltaTime, Offset, player) && !Exiting)
		{
			Exiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, -1000f, 3f, ForceResetSpeed: true);
		}
		if (Exiting && lerper.Value < -800f)
		{
			result = true;
		}
		return result;
	}

	public void DrawStaminaRewardScreenManager(SpriteBatch pointspritebatch)
	{
		gachaBG.DrawGachaRevealBG(pointspritebatch, Offset);
		TextFunctions.DrawJustifiedText(TextToDraw, Textobject.scale, Textobject.vLocation + Offset, Textobject.GetColour(), Textobject.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		staminadescription.DrawStaminaDescrioptionPargaraph(pointspritebatch, Offset);
		staminabar.DrawStaminaBar(pointspritebatch, Offset, IsOnNewBoatSummary: true);
		okbutton.DrawOKBtnManger(pointspritebatch, Offset);
	}
}
