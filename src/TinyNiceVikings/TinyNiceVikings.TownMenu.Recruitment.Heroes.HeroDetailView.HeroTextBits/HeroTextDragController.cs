using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Input;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView.HeroTextBits;

internal class HeroTextDragController
{
	public Vector2 CurrentOffset;

	private float MaxDrag;

	public bool DragIconsIsActive;

	private bool AllowDrag;

	public HeroTextDragController(float HeightOfBox, float EntireHeightOfIcons)
	{
		DragIconsIsActive = false;
		MaxDrag = EntireHeightOfIcons - HeightOfBox;
		if (EntireHeightOfIcons > HeightOfBox)
		{
			AllowDrag = true;
		}
	}

	public void UpdateHeroWeaponDragController(TouchInput touchinput)
	{
		if (!AllowDrag)
		{
			return;
		}
		if (touchinput.DragActive)
		{
			if (touchinput.DragVector.Length() > 10f)
			{
				DragIconsIsActive = true;
				CurrentOffset.Y += SpringDrag.UpdateSpringyDrag(touchinput.DragActive, touchinput.DragVectorThisFrame.Y, 100f, 0f - MaxDrag, 0f, CurrentOffset.Y);
				touchinput.CancelNextTapRelease = true;
			}
		}
		else
		{
			CurrentOffset.Y += SpringDrag.UpdateSpringyDrag(touchinput.DragActive, 0f, 100f, 0f - MaxDrag, 0f, CurrentOffset.Y);
			if (DragIconsIsActive)
			{
				DragIconsIsActive = false;
			}
		}
	}
}
