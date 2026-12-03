using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.LandBattleTutorials;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower;

internal class SiregeTowerButtonManager
{
	private UITextButton UpgradeButton;

	private UITextButton BackButton;

	private LerpHandler_Float lerper;

	private Vector2 BTNOffset;

	private bool SwitchingToUpradeView;

	private bool Active;

	private bool BlockBackButton;

	public SiregeTowerButtonManager(Player player)
	{
		BlockBackButton = false;
		if (!player.stats.IsNewTutorialShown(NEWTUTORIALS.LandBattleShowSiegeTowerManageInfo))
		{
			BlockBackButton = true;
		}
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleShowSiegeTowerManageInfo)
		{
			BlockBackButton = true;
		}
		Active = true;
		UpgradeButton = new UITextButton(Localization.GetText(738), 0.66666f);
		UpgradeButton.vLocation = new Vector2(330f, 310f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		lerper = new LerpHandler_Float();
		ResetAfterViewingSUbPage();
		BackButton = ButtonGetter.GetBackButton();
	}

	public void StartRaid()
	{
		LerpOff();
		Active = false;
	}

	private void LerpOff()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -512f, 3f);
	}

	public void ResetAfterViewingSUbPage()
	{
		lerper.SetLerp(SetStartingSize: true, -512f, 0f, 3f);
		BTNOffset = new Vector2(lerper.Value, 0f);
		SwitchingToUpradeView = false;
	}

	public bool UpdateSiregeTowerButtonManager(float DeltaTime, Player player, bool ShowingUpgradeView, out bool ClickedBack)
	{
		ClickedBack = false;
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		BTNOffset = new Vector2(lerper.Value, 0f);
		if (Active)
		{
			if (lerper.Value == 0f && !ShowingUpgradeView)
			{
				bool flag = UpgradeButton.IsClicked(player.player.touchinput, BTNOffset, 5f, 20f);
				ClickedBack = BackButton.IsClicked(player.player.touchinput, BTNOffset, 5f, 20f);
				if (player.inputmap.BackTapped)
				{
					player.inputmap.ConsumBackButton();
					ClickedBack = true;
				}
				if (BlockBackButton)
				{
					ClickedBack = false;
				}
				if (flag | ClickedBack)
				{
					if (flag & ClickedBack)
					{
						ClickedBack = false;
					}
					if (flag)
					{
						SwitchingToUpradeView = true;
					}
					LerpOff();
				}
			}
			if (SwitchingToUpradeView && lerper.Value < -500f)
			{
				SwitchingToUpradeView = false;
				result = true;
			}
		}
		return result;
	}

	public void DrawSiregeTowerButtonManager(SpriteBatch pointspritebatch)
	{
		if (lerper.Value > -500f)
		{
			UpgradeButton.DrawButton(pointspritebatch, BTNOffset);
			if (!BlockBackButton)
			{
				BackButton.DrawButton(pointspritebatch, BTNOffset);
			}
		}
	}
}
