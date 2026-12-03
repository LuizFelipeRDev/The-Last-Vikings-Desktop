using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen;

internal class PVP_Buttons
{
	private UITextButton BackButton;

	private UITextButton PlayButton;

	private LerpHandler_Float lerper;

	private bool BlockPlay;

	private LerpHandler_Float ExtraPlaylerper;

	public PVP_Buttons(bool BoatIsLong)
	{
		float num = 80f;
		BackButton = ButtonGetter.GetBackButton();
		BackButton.vLocation.X = num;
		PlayButton = new UITextButton(Localization.GetText(251));
		PlayButton.vLocation = new Vector2(1024f - num, Sengine.ReferenceScreenRes.Y - (Sengine.ReferenceScreenRes.Y - 675f) * Sengine.ScreenRatioUpwardsMultiplier.Y);
		if (BoatIsLong)
		{
			BackButton.vLocation.Y = Sengine.ReferenceScreenRes.Y - (Sengine.ReferenceScreenRes.Y - 605f) * Sengine.ScreenRatioUpwardsMultiplier.Y;
			PlayButton.vLocation.Y = BackButton.vLocation.Y;
		}
		lerper = new LerpHandler_Float();
		ExtraPlaylerper = new LerpHandler_Float();
	}

	public void LerpOn()
	{
		lerper.SetLerp(SetStartingSize: true, 600f, 0f, 3f);
	}

	public void CheckPlayButtonAllowed(Player player, bool ForceInstant)
	{
		if (player.herostatusinfo.HeroesForPVP.Count == 0)
		{
			BlockPlay = true;
			ExtraPlaylerper.SetLerp(SetStartingSize: false, 0f, 200f, 3f);
			if (ForceInstant)
			{
				ExtraPlaylerper.Value = ExtraPlaylerper.TargetValue;
			}
		}
		else
		{
			BlockPlay = false;
			if (ExtraPlaylerper.Value > 200f)
			{
				ExtraPlaylerper.Value = 200f;
			}
			ExtraPlaylerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f);
		}
	}

	public void UpdatePVP_Buttons(float DeltaTime, Player player, out bool PressedBack, out bool PressedPlay, bool IsForBoat)
	{
		PressedBack = false;
		PressedPlay = false;
		lerper.UpdateLerpHandler(DeltaTime);
		if (lerper.Value == 0f)
		{
			PressedBack = BackButton.IsClicked(player.player.touchinput, Vector2.Zero);
			if (player.inputmap.BackTapped)
			{
				PressedBack = true;
				player.inputmap.ConsumBackButton();
			}
			if (!BlockPlay)
			{
				PressedPlay = PlayButton.IsClicked(player.player.touchinput, Vector2.Zero);
			}
			if ((PressedBack | PressedPlay) && IsForBoat)
			{
				lerper.SetLerp(SetStartingSize: false, 0f, 600f, 3f);
			}
		}
		ExtraPlaylerper.UpdateLerpHandler(DeltaTime);
	}

	public void DrawPVP_Buttons(SpriteBatch pointspritebatch, bool IsForBoat, Vector2 OffsetIfBoat)
	{
		if (!IsForBoat)
		{
			BackButton.DrawButton(pointspritebatch, OffsetIfBoat);
			return;
		}
		BackButton.DrawButton(pointspritebatch, new Vector2(0f - lerper.Value, 0f));
		PlayButton.DrawButton(pointspritebatch, new Vector2(lerper.Value, ExtraPlaylerper.Value * Sengine.ScreenRatioUpwardsMultiplier.Y));
	}
}
