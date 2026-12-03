using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.VomitBalls.VomitBallButtons;

internal class VomitBallButtonManager
{
	private VomitBallButtonFrame vomitballframe;

	private VomitButtonFeaturedItem featureditems;

	public bool Active;

	private VomitButton_Button vomitbutton_button;

	private LerpHandler_Float lerper;

	public VomitBallButtonManager(GachaPair gacha, Player player)
	{
		vomitballframe = new VomitBallButtonFrame(gacha, player);
		vomitballframe.vLocation = new Vector2(0f, -350f);
		Active = false;
		featureditems = new VomitButtonFeaturedItem(gacha, player);
		vomitbutton_button = new VomitButton_Button();
		lerper = new LerpHandler_Float();
	}

	public void CheckCost(GachaPair gacha, Player player)
	{
		vomitballframe.CheckCost(gacha, player);
	}

	public void ActivateButton()
	{
		Active = true;
		lerper.SetLerp(SetStartingSize: true, 768f, 0f, 3f);
	}

	public void CancelThisEntry(bool Instant)
	{
		if (Instant)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, 768f, 5f);
		}
	}

	public bool UpdateVomitBallButtonManager(float DeltaTime, Vector2 Offset, Player player, ref bool SomethingHasBeenPressed, bool BlockTapAndMainDisplay, out bool PressedINfo)
	{
		bool result = false;
		PressedINfo = false;
		if (Active && !BlockTapAndMainDisplay)
		{
			Offset.Y += lerper.Value;
			lerper.UpdateLerpHandler(DeltaTime);
			result = vomitballframe.updateVomitBallButtonFrame(Offset, player, DeltaTime, ref SomethingHasBeenPressed, lerper.Value == 0f, BlockTapAndMainDisplay, out PressedINfo);
			if (lerper.Value != 0f)
			{
				result = false;
				PressedINfo = false;
			}
			featureditems.UpdateVomitButtonFeaturedItem(DeltaTime, player);
			vomitbutton_button.UpdateVomitButton_Button(Offset, player);
		}
		return result;
	}

	public void DrawVomitBallButtonManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Active)
		{
			Offset.Y += lerper.Value;
			vomitballframe.DrawVomitBallButtonFrame(pointspritebatch, Offset);
			featureditems.DrawVomitButtonFeaturedItem(pointspritebatch, Offset + vomitballframe.vLocation);
			vomitbutton_button.DrawVomitButton_Button(pointspritebatch, Offset + vomitballframe.vLocation);
		}
	}
}
