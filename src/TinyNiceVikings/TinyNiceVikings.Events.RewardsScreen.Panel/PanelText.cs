using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.RewardsScreen.Panel;

internal class PanelText
{
	private GameObject Title;

	private string TitleText;

	private GameObject Claim;

	private string ClaimText;

	private string ClaimTextStringB;

	private bool Future;

	private bool Past;

	private bool FLASHYSTRINGS;

	private Vector2 LineBPosExtra;

	private string RankText;

	private bool DrawRank;

	public bool CanClaim;

	public PanelText(Player player, int Page, bool HasClaimed, int Score, int Rank)
	{
		RankText = "RANK: " + Rank;
		if (Score > 0 && Rank != -1)
		{
			DrawRank = true;
		}
		CanClaim = false;
		float num = 20f;
		float num2 = -200f;
		Title = new GameObject();
		Title.scale = AssetContainer.TextScaleFour;
		Title.vLocation = new Vector2(-200f, num);
		Title.SetAllColours(ColourData.GoldTextColour);
		num += 40f;
		Future = false;
		Past = false;
		TitleText = " ";
		switch (Page)
		{
		case -1:
			Past = true;
			if (CurrentEventStaticHolder.HasEventInThePast)
			{
				TitleText = CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: true).EventDisplayName;
			}
			break;
		case 0:
			if (CurrentEventStaticHolder.HasEventInTheFuture)
			{
				TitleText = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).EventDisplayName;
			}
			break;
		case 1:
			Future = true;
			if (CurrentEventStaticHolder.HasEventInTheFuture)
			{
				TitleText = CurrentEventStaticHolder.QuickGetEventFrom_FUTURE_CheckFirst(QuickGet: true).EventDisplayName;
				Future = true;
			}
			break;
		}
		FLASHYSTRINGS = false;
		Claim = new GameObject();
		Claim.scale = AssetContainer.TextBoxTextSize;
		Claim.vLocation = new Vector2(-200f, num);
		LineBPosExtra = new Vector2(0f, 30f);
		num += 60f;
		Claim.SetAllColours(ColourData.GoldTextColour);
		if (Future)
		{
			ClaimText = Localization.GetText(238);
			ClaimTextStringB = Localization.GetText(239);
			return;
		}
		if (!Past)
		{
			ClaimText = Localization.GetText(240);
			ClaimTextStringB = Localization.GetText(241);
			return;
		}
		ClaimText = Localization.GetText(242);
		if (!HasClaimed)
		{
			ClaimTextStringB = Localization.GetText(243);
			FLASHYSTRINGS = true;
			CanClaim = true;
			Claim.SetAllColours(ColourData.MainGreen);
		}
		else if (Score == 0)
		{
			ClaimTextStringB = Localization.GetText(244);
		}
		else
		{
			ClaimTextStringB = Localization.GetText(245);
		}
	}

	public void UpdatePanelText()
	{
		if (FLASHYSTRINGS)
		{
			Claim.fAlpha = FlashingAlpha.Medium.fAlpha * 0.5f + 0.5f;
		}
	}

	public void Reset(bool HasClaimed)
	{
		if (HasClaimed)
		{
			ClaimTextStringB = Localization.GetText(245);
			FLASHYSTRINGS = false;
			Claim.SetAllColours(ColourData.GoldTextColour);
		}
	}

	public void DrawPanelText(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawTextWithDropShadow(TitleText, Title.scale, Title.vLocation + Offset, Title.GetColour(), Title.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		TextFunctions.DrawTextWithDropShadow(ClaimText, Claim.scale, Claim.vLocation + Offset, Claim.GetColour(), Claim.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		TextFunctions.DrawTextWithDropShadow(ClaimTextStringB, Claim.scale, Claim.vLocation + Offset + LineBPosExtra, Claim.GetColour(), Claim.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		if (DrawRank)
		{
			TextFunctions.DrawTextWithDropShadow(RankText, Title.scale, Title.vLocation + Offset + LineBPosExtra + new Vector2(0f, 200f * Sengine.ScreenRatioUpwardsMultiplier.Y), Title.GetColour(), Title.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
	}
}
