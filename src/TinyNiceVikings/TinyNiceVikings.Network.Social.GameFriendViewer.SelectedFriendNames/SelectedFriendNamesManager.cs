using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;

namespace TinyNiceVikings.Network.Social.GameFriendViewer.SelectedFriendNames;

internal class SelectedFriendNamesManager
{
	internal static float CurrentInputMaskHeight;

	private LerpHandler_Float lerper;

	private SelectedPlayersNameList namelist;

	private UnderFrame unederframe;

	private ButtonsForFriendPicker buttons;

	private float BaseOffsetWithButtons;

	private bool Exiting;

	private FRIENDSLISTVIEWERTYPE mode;

	private string NemesisSelectedAtStartOfScreen;

	public SelectedFriendNamesManager(FRIENDSLISTVIEWERTYPE thismode)
	{
		Exiting = false;
		mode = thismode;
		namelist = new SelectedPlayersNameList(thismode);
		CurrentInputMaskHeight = Sengine.ReferenceScreenRes.Y;
		lerper = new LerpHandler_Float();
		unederframe = new UnderFrame();
		buttons = new ButtonsForFriendPicker(thismode);
		BaseOffsetWithButtons = 100f;
		lerper.SetLerp(SetStartingSize: true, 0f, BaseOffsetWithButtons, 3f);
	}

	public void SetUpNemesisView(Player player, int ButtonIndex)
	{
		bool flag = false;
		NemesisSelectedAtStartOfScreen = "";
		if (ButtonIndex == 0 && player.playerpvpinfo.HasSelectedANemesis)
		{
			NemesisSelectedAtStartOfScreen = player.playerpvpinfo.SelectedNemesisDisplayName;
			flag = true;
		}
		if (flag && !string.IsNullOrEmpty(NemesisSelectedAtStartOfScreen))
		{
			namelist.Select(WasSelection: false, NemesisSelectedAtStartOfScreen, IsInitialSetUp: true);
		}
	}

	public void NewPlayerSelectedOrUnselected(bool WasSelection, string PlayerDisplayName, int CurrentlySelectedPlayers)
	{
		if (Exiting)
		{
			return;
		}
		if (WasSelection && lerper.TargetValue != 200f)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, 200f, 3f);
			buttons.ActivateGoButton();
			namelist.Select(WasSelection, PlayerDisplayName);
			if (mode == FRIENDSLISTVIEWERTYPE.SelectNemesis)
			{
				buttons.SetGoButtonType(Localization.GetText(1262));
			}
		}
		else if (WasSelection)
		{
			namelist.Select(WasSelection, PlayerDisplayName);
		}
		else
		{
			if (CurrentlySelectedPlayers != 0 || WasSelection)
			{
				return;
			}
			lerper.SetLerp(SetStartingSize: false, 0f, BaseOffsetWithButtons, 3f);
			buttons.ActivateGoButton(Activate: false);
			if (mode == FRIENDSLISTVIEWERTYPE.SelectNemesis)
			{
				if (!string.IsNullOrEmpty(NemesisSelectedAtStartOfScreen))
				{
					namelist.Select(WasSelection, NemesisSelectedAtStartOfScreen);
					buttons.SetGoButtonType(Localization.GetText(1261));
					buttons.ActivateGoButton();
					lerper.SetLerp(SetStartingSize: false, 0f, 150f, 3f);
				}
				else
				{
					namelist.Select(WasSelection, NemesisSelectedAtStartOfScreen, IsInitialSetUp: true);
				}
			}
			else
			{
				namelist.Select(WasSelection, PlayerDisplayName);
			}
		}
	}

	public void UpdateSelectedFriendNamesManager(float DeltaTime, Player player, out bool GoBack, out bool GoForwards)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		CurrentInputMaskHeight = Sengine.ReferenceScreenRes.Y - lerper.Value;
		GoBack = false;
		GoForwards = false;
		buttons.UpdateButtonsForFriendPicker(DeltaTime, player, out GoBack, out GoForwards);
		if ((GoBack | GoForwards) && !Exiting)
		{
			Exiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f);
		}
	}

	public void DrawSelectedFriendNamesManager(SpriteBatch pointspritebatch)
	{
		unederframe.DrawUnderFrame(pointspritebatch, 0f - lerper.Value);
		namelist.DrawSelectedPlayersNameList(pointspritebatch, new Vector2(0f, Sengine.ReferenceScreenRes.Y - lerper.Value));
		buttons.DrawButtonsForFriendPicker(pointspritebatch, Vector2.Zero);
	}
}
