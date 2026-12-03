using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.PreBattleDisplay.MainPage;

internal class MainPageHeadingButtons
{
	public List<UITextButton> buttons;

	private bool HasLeftButton;

	private bool HasRightButton;

	public bool BlockZeroPage;

	internal static float YHeightForButtons = 180f;

	private bool IsPreviousEventPAGE_ANDnEXTpAGEbUTTONdISABLED;

	private bool DrawNewOnRightButton;

	private HeadingButtonNew newheader;

	public MainPageHeadingButtons(int PageIndex)
	{
		DrawNewOnRightButton = false;
		buttons = new List<UITextButton>();
		HasLeftButton = false;
		HasRightButton = false;
		switch (PageIndex)
		{
		case 0:
			if (CurrentEventStaticHolder.HasEventInThePast)
			{
				HasLeftButton = true;
			}
			if (CurrentEventStaticHolder.HasEventInTheFuture)
			{
				HasRightButton = true;
			}
			break;
		case -1:
			if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				HasRightButton = true;
			}
			else if (CurrentEventStaticHolder.HasEventInTheFuture)
			{
				HasRightButton = true;
				BlockZeroPage = true;
			}
			else
			{
				IsPreviousEventPAGE_ANDnEXTpAGEbUTTONdISABLED = true;
				newheader = new HeadingButtonNew();
			}
			break;
		case 1:
			if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				HasLeftButton = true;
			}
			else if (CurrentEventStaticHolder.HasEventInThePast)
			{
				HasLeftButton = true;
				BlockZeroPage = true;
			}
			break;
		}
		UITextButton uITextButton = new UITextButton("<<", 0.6666f)
		{
			vLocation = new Vector2(100f, YHeightForButtons)
		};
		if (HasLeftButton)
		{
			buttons.Add(uITextButton);
		}
		UITextButton uITextButton2 = new UITextButton(">>", 0.6666f)
		{
			vLocation = new Vector2(924f, YHeightForButtons)
		};
		if (!HasRightButton)
		{
			uITextButton2.SetToGreyedOut();
		}
		buttons.Add(uITextButton2);
		if (!HasLeftButton)
		{
			uITextButton.SetToGreyedOut();
			buttons.Add(uITextButton);
		}
	}

	public void UpdateMainPageHeadingButtons(Vector2 Offset, Player player, out bool GoToNextPage, out bool GoToPreviousPage, float DeltaTime)
	{
		GoToNextPage = false;
		GoToPreviousPage = false;
		if (Offset.X == 0f)
		{
			if (IsPreviousEventPAGE_ANDnEXTpAGEbUTTONdISABLED && (CurrentEventStaticHolder.HasCurrentlyActiveEvent || CurrentEventStaticHolder.HasEventInTheFuture))
			{
				buttons[0].bActive = true;
				IsPreviousEventPAGE_ANDnEXTpAGEbUTTONdISABLED = false;
				DrawNewOnRightButton = true;
			}
			for (int i = 0; i < buttons.Count; i++)
			{
				if (!buttons[i].IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f))
				{
					continue;
				}
				if (i == 0)
				{
					if (HasLeftButton)
					{
						GoToPreviousPage = true;
					}
					else
					{
						GoToNextPage = true;
					}
				}
				else
				{
					GoToNextPage = true;
				}
			}
		}
		if (DrawNewOnRightButton)
		{
			newheader.UpdateHeadingButtonNew(DeltaTime);
		}
	}

	public void DrawPageHeadingButtons(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < buttons.Count; i++)
		{
			buttons[i].DrawButton(pointspritebatch, Offset);
		}
		if (DrawNewOnRightButton && buttons.Count > 0)
		{
			newheader.DrawHeadingButtonNew(pointspritebatch, buttons[0].vLocation + Offset);
		}
	}
}
