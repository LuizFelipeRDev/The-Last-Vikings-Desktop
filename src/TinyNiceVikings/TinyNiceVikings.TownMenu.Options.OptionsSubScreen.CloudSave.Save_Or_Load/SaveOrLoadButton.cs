using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.Save_Or_Load;

internal class SaveOrLoadButton
{
	private UITextButton SaveToCloudButton;

	private UITextButton LoadFromCloudButton;

	private LerpHandler_Float lerper;

	private UITextButton BackButton;

	private bool Exiting;

	private bool UseSpringCenterCLoudSave;

	private UITextButton GamCentreCloudSave;

	internal static string GetCloudPlatform()
	{
		return Localization.GetText(1742);
	}

	public SaveOrLoadButton()
	{
		float num = 170f;
		float num2 = 380f;
		if (FlagSettings.UseSpringCentreSignIn)
		{
			num = 110f;
			num2 = 320f;
		}
		SaveToCloudButton = new UITextButton("XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX", 0.6666f);
		SaveToCloudButton.SetText(Localization.GetText(1743));
		LoadFromCloudButton = new UITextButton("XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX", 0.6666f);
		LoadFromCloudButton.SetText(Localization.GetText(1744));
		SaveToCloudButton.vLocation = new Vector2(512f, num2);
		LoadFromCloudButton.vLocation = new Vector2(512f, num2 + num);
		GamCentreCloudSave = new UITextButton("XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX", 0.6666f);
		GamCentreCloudSave.vLocation = new Vector2(512f, num2 + num + num);
		GamCentreCloudSave.SetText(Localization.GetText(1399) + GetCloudPlatform());
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		BackButton = ButtonGetter.GetBackButton();
		Exiting = false;
	}

	public bool UpdateSaveOrLoadButton(out bool TouchedSave, out bool TouchedLoad, Player player, float DeltaTme, ref bool ExitNow)
	{
		bool flag = false;
		if (Sengine.WorldOriginandScale.Y < -1000f || Exiting)
		{
			lerper.UpdateLerpHandler(DeltaTme);
		}
		TouchedSave = SaveToCloudButton.IsClicked(player.player.touchinput, new Vector2(0f, lerper.Value), 0f, 10f);
		TouchedLoad = LoadFromCloudButton.IsClicked(player.player.touchinput, new Vector2(0f, lerper.Value), 0f, 10f);
		if (FlagSettings.UseSpringCentreSignIn)
		{
			flag = GamCentreCloudSave.IsClicked(player.player.touchinput, new Vector2(0f, lerper.Value), 0f, 10f);
		}
		bool flag2 = BackButton.IsClicked(player.player.touchinput, new Vector2(lerper.Value, 0f));
		if (player.inputmap.BackTapped)
		{
			player.inputmap.ConsumBackButton();
			flag2 = true;
		}
		if ((TouchedSave | TouchedLoad) || flag || flag2)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
			Exiting = true;
			if (TouchedLoad)
			{
				CloudSaveManager.nextcloudsavestate = CloudSaveState.ConfirmLoad;
			}
			if (flag)
			{
				CloudSaveManager.nextcloudsavestate = CloudSaveState.GC_CloudsaveSetUp;
			}
			else if (TouchedSave)
			{
				CloudSaveManager.nextcloudsavestate = CloudSaveState.ConfirmSave;
			}
		}
		if (Exiting && lerper.Value < -600f)
		{
			ExitNow = true;
		}
		return flag2;
	}

	public void DrawSaveOrLoadButton(SpriteBatch pointspritebatch)
	{
		SaveToCloudButton.DrawButton(pointspritebatch, new Vector2(0f, lerper.Value));
		LoadFromCloudButton.DrawButton(pointspritebatch, new Vector2(0f, lerper.Value));
		if (FlagSettings.UseSpringCentreSignIn)
		{
			GamCentreCloudSave.DrawButton(pointspritebatch, new Vector2(0f, lerper.Value));
		}
		BackButton.DrawButton(pointspritebatch, new Vector2(lerper.Value, 0f));
	}
}
