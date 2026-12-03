using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.LanguageSelect;

internal class LanguageSelectManager
{
	private List<LanguageFlag> languageflags;

	private Language originallanguage;

	private Language LanguageSelectedInThisMenu;

	private UITextButton backbutton;

	private UITextButton confirmbutton;

	private float lerpspeed = 1.7f;

	private bool FlagsAreLerping = false;

	private LerpHandler_Float ButtonLerper;

	private LerpHandler_Float Backbuttonlerper;

	private Vector2 ButtonOffset;

	private Vector2 BackButtonOffset;

	public LanguageSelectManager(Player player)
	{
		originallanguage = player.GetLanguage();
		LanguageSelectedInThisMenu = originallanguage;
		languageflags = new List<LanguageFlag>();
		languageflags.Add(new LanguageFlag(Language.English, player.GetLanguage(), 0));
		languageflags.Add(new LanguageFlag(Language.Japanese, player.GetLanguage(), 1));
		languageflags.Add(new LanguageFlag(Language.Russian, player.GetLanguage(), 2));
		int num = 200;
		languageflags[0].vLocation.X = 512 - num;
		languageflags[1].vLocation.X = 512f;
		languageflags[2].vLocation.X = 512 + num;
		for (int i = 0; i < languageflags.Count; i++)
		{
			languageflags[i].vLocation.Y = 384f;
		}
		ButtonLerper = new LerpHandler_Float();
		Backbuttonlerper = new LerpHandler_Float();
		backbutton = ButtonGetter.GetBackButton();
	}

	public bool UpdateLanguageSelectManager(Player player, float DeltaTime, Vector2[] MultiTouchTapArray)
	{
		ButtonLerper.UpdateLerpHandler(DeltaTime);
		ButtonOffset = new Vector2(0f, ButtonLerper.Value);
		Backbuttonlerper.UpdateLerpHandler(DeltaTime);
		BackButtonOffset = new Vector2(0f, Backbuttonlerper.Value);
		for (int i = 0; i < languageflags.Count; i++)
		{
			if (!languageflags[i].UpdateLanguageFlag(player, DeltaTime) || languageflags[i].GetSelected())
			{
				continue;
			}
			LanguageSelectedInThisMenu = languageflags[i].thislanguage;
			for (int j = 0; j < languageflags.Count; j++)
			{
				if (i != j)
				{
					languageflags[j].Select(Select: false);
				}
			}
			languageflags[i].Select(Select: true);
			DoNew();
		}
		if (backbutton.IsClicked(player.player.touchinput, BackButtonOffset))
		{
			for (int k = 0; k < languageflags.Count; k++)
			{
				languageflags[k].Exit(k);
			}
			FlagsAreLerping = true;
		}
		if (FlagsAreLerping && languageflags[languageflags.Count - 1].lerper.Value == 1f)
		{
			FlagsAreLerping = false;
			return true;
		}
		if (confirmbutton != null && ButtonLerper.Value == 0f && confirmbutton.IsClicked(player.player.touchinput, ButtonOffset))
		{
			ButtonLerper.SetLerp(SetStartingSize: false, 0f, 512f, 3f);
			originallanguage = LanguageSelectedInThisMenu;
			player.SetLanguage(LanguageSelectedInThisMenu);
			Localization.SetUserLanguage(LanguageSelectedInThisMenu);
			Localization.ReloadLocalization();
			player.SaveThisPlayer();
		}
		return false;
	}

	public void DoNew()
	{
		if (originallanguage != LanguageSelectedInThisMenu)
		{
			if (confirmbutton == null)
			{
				confirmbutton = ButtonGetter.GetOKButton();
			}
			ButtonLerper.SetLerp(SetStartingSize: false, 512f, 0f, 3f);
		}
		else if (confirmbutton != null)
		{
			ButtonLerper.SetLerp(SetStartingSize: false, 0f, 512f, 3f);
		}
	}

	public void DrawLanguageSelectManager(Vector2 offset)
	{
		for (int i = 0; i < languageflags.Count; i++)
		{
			languageflags[i].DrawLanguageFlag(Vector2.Zero);
		}
		backbutton.DrawButton(AssetContainer.pointspritebatch, BackButtonOffset);
		if (confirmbutton != null)
		{
			confirmbutton.DrawButton(AssetContainer.pointspritebatch, ButtonOffset);
		}
	}
}
