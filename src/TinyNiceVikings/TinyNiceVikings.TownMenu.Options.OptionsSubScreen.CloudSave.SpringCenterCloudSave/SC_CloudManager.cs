using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.Save_Or_Load;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.SpringCenterCloudSave;

internal class SC_CloudManager
{
	private Vector2 LetOffset;

	private LerpHandler_Float lerper;

	private MessageOnlySubScreen messagescreen;

	public bool DidLoadFromCloud;

	public string NewCloudSaveString;

	private GPGS_CloudSave GCxloudsave;

	private UITextButton backbrn;

	private UITextButton ManageBTN;

	private bool Exiting;

	public SC_CloudManager(Player player, ValkyrieWithTextBox valkyrie)
	{
		valkyrie.SetNewText(string.Format(Localization.GetText(1725), SaveOrLoadButton.GetCloudPlatform()), SpeechDirection.RIGHT);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		GCxloudsave = new GPGS_CloudSave();
		GCxloudsave.OpenCloudSaveDialogue(player, GetSaveDescriptor(player), GetSaveFileName());
		backbrn = ButtonGetter.GetBackButton();
		ManageBTN = new UITextButton(Localization.GetText(738));
		ManageBTN.vLocation = new Vector2(900f, ManageBTN.vLocation.Y);
		Exiting = false;
	}

	public bool UpdateSC_CloudManager(float DeltaTime, Player player, ValkyrieWithTextBox valkyrie)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		LetOffset = new Vector2(lerper.Value, 0f);
		bool flag = false;
		if (GCxloudsave.CheckCloudSaveDislogueStatus(DeltaTime))
		{
			DidLoadFromCloud = GCxloudsave.HasLoadedSave;
			NewCloudSaveString = GCxloudsave.SaveStringReturned;
			if (DidLoadFromCloud)
			{
				valkyrie.SetNewText(Localization.GetText(1727), SpeechDirection.RIGHT);
			}
			else if (GCxloudsave.LoadError_StringLengthZero)
			{
				valkyrie.SetNewText("DOWNLOAD FAILED...DUE TO MYSTERY", SpeechDirection.RIGHT);
			}
			else
			{
				valkyrie.SetNewText(Localization.GetText(1728), SpeechDirection.RIGHT);
			}
		}
		bool flag2 = false;
		if (lerper.Value == 0f)
		{
			flag2 = backbrn.IsClicked(player.player.touchinput, Vector2.Zero);
			if (player.inputmap.BackTapped)
			{
				flag2 = true;
			}
			player.inputmap.BackTapped = false;
		}
		if (flag2 && !Exiting)
		{
			Exiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 1040f, 3f);
			valkyrie.FlyOff();
		}
		if (Exiting && lerper.Value > 1024f)
		{
			result = true;
		}
		return result;
	}

	private static string GetSaveFileName()
	{
		return "SAVE" + DateTime.Now.Day + "_" + DateTime.Now.Month + "_" + DateTime.Now.Year + "_" + DateTime.Now.Hour + "_" + DateTime.Now.Second;
	}

	private static string GetSaveDescriptor(Player player)
	{
		return player.stats.TotalRaidsAttempted + " RAIDS, " + player.stats.PVPBattlesTotal + " PVP BATTLES " + player.inventory.Gipc(VallidateValue: true) + " HACK SILVER";
	}

	public void DrawSC_CloudManager(SpriteBatch pointspritebatch)
	{
		backbrn.DrawButton(pointspritebatch, new Vector2(lerper.Value, 0f));
	}
}
