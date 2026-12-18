using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Pets.InGame;

namespace TinyNiceVikings.TownMenu.PotionTavern.PetUI.InfoTab;

internal class PDInfoTabManager
{
	internal static float PetInfoTabWidth = 200f;

	private LeftSliderSixSlice Background;

	private HeadingManager heading;

	private PetButtonManager petbuttonmanager;

	private ParagraphTextManager paragraph;

	private TokenCounter tokencounter;

	private LerpHandler_Float lerper;

	public PDInfoTabManager(Player player)
	{
		heading = new HeadingManager(PetInfoTabWidth);
		Background = new LeftSliderSixSlice(PetInfoTabWidth);
		petbuttonmanager = new PetButtonManager(PetInfoTabWidth, player, PETTYPE.None);
		tokencounter = new TokenCounter(PETTYPE.None, player);
		paragraph = new ParagraphTextManager(PETTYPE.None, player, PetPanelStatues.NothingSelected, tokencounter.bActive);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -230f, 0f, 3f);
	}

	internal void AddKeyboardFocusTargets(Vector2 offset, System.Collections.Generic.List<KeyboardFocusTarget> targets)
	{
		Vector2 tabOffset = new Vector2(offset.X + lerper.Value, offset.Y);
		petbuttonmanager.AddKeyboardFocusTargets(tabOffset, targets);
	}

	public void NewPetSelected(Player player, PETTYPE pettype)
	{
		petbuttonmanager = new PetButtonManager(PetInfoTabWidth, player, pettype);
		tokencounter = new TokenCounter(pettype, player);
		paragraph = new ParagraphTextManager(pettype, player, petbuttonmanager.petPanelStatues, tokencounter.bActive);
		lerper.SetLerp(SetStartingSize: true, -230f, 0f, 3f, ForceResetSpeed: true);
	}

	public bool UpdatePDInfoTabManager(Player player, float DeltaTime, Vector2 Offset)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		Offset.X += lerper.Value;
		bool result = petbuttonmanager.UpdatePetButtonManager(DeltaTime, player, Offset);
		bool flag = false;
		bool flag2 = false;
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f && player.player.touchinput.MultiTouchTapArray[0].X <= PetInfoTabWidth)
		{
			flag = true;
		}
		if (player.player.touchinput.ReleaseTapArray[0].X >= 0f && player.player.touchinput.ReleaseTapArray[0].X <= PetInfoTabWidth)
		{
			flag2 = true;
		}
		if (flag2)
		{
			player.player.touchinput.ReleaseTapArray[0].X = -10000f;
		}
		else if (flag)
		{
			player.player.touchinput.MultiTouchTapArray[0].X = -10000f;
		}
		return result;
	}

	public void DrawPDInfoTabManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X += lerper.Value;
		Background.DrawLeftSliderSixSlice(pointspritebatch, Offset);
		heading.DrawHeadingManager(Offset, pointspritebatch);
		petbuttonmanager.DrawPetButtonManager(pointspritebatch, Offset);
		tokencounter.DrawTokenCounter(Offset, pointspritebatch);
		paragraph.DrawParagraphTextManager(pointspritebatch, Offset);
	}
}
