using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.VikingCharacters;
using TinyNiceVikings.VikingCharacters.CharacterManager.ShopKeepers;
using TinyNiceVikings.VikingCharacters.VikingCharacters.CharacterManager.ShopKeepers;

namespace TinyNiceVikings.TownMenu.Recruitment.ShopHintText;

internal class ShopHintTextManager
{
	private ScreenFade fade;

	internal static bool TipTextActive;

	private float Timer;

	private bool Exiting;

	private bool ThisWasLastEntry;

	private int Index;

	private bool IsHeroScreen;

	public ShopHintTextManager()
	{
		TipTextActive = false;
		fade = new ScreenFade(Game1.WHitePixelRect);
	}

	public void Activate(Player player, WorldCharacterManager worldcharactermanager, RecruitGuy recruitguy, bool _IsHeroScreen, BoatYardGuy boatyardguy)
	{
		Exiting = false;
		IsHeroScreen = _IsHeroScreen;
		Timer = 0f;
		TipTextActive = true;
		player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
		fade.BeginCustomFade(FadeToBlack: true, 0.6f);
		worldcharactermanager.heromanager.StopTalking();
		Index = 0;
		ThisWasLastEntry = false;
		if (boatyardguy != null)
		{
			boatyardguy.DoHeroHintnextLine(ref Index, ref ThisWasLastEntry, player);
		}
		else
		{
			recruitguy.DoHeroHintnextLine(ref Index, ref ThisWasLastEntry, player, IsHeroScreen);
		}
	}

	public void UpdatehopHintTextManager(float DeltaTime, Player player, RecruitGuy recruitguy, BoatYardGuy boatyardguy)
	{
		if (!TipTextActive)
		{
			return;
		}
		if (Timer < 0.8f)
		{
			Timer += DeltaTime;
		}
		else
		{
			bool flag = false;
			if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped || PC_KeyState.E_PressedThisFrame)
			{
				flag = true;
			}
			if (!ThisWasLastEntry)
			{
				if (flag)
				{
					if (boatyardguy != null)
					{
						if (boatyardguy.BoatYardmanz.personalTextBox.textbox.paragraph.ParagraphIsComplete)
						{
							boatyardguy.DoHeroHintnextLine(ref Index, ref ThisWasLastEntry, player);
						}
						else
						{
							boatyardguy.BoatYardmanz.personalTextBox.textbox.AutoCompleteParagraph();
						}
					}
					else if (recruitguy.RecruitGuymanz.personalTextBox.textbox.paragraph.ParagraphIsComplete)
					{
						recruitguy.DoHeroHintnextLine(ref Index, ref ThisWasLastEntry, player, IsHeroScreen);
					}
					else
					{
						recruitguy.RecruitGuymanz.personalTextBox.textbox.AutoCompleteParagraph();
					}
				}
			}
			else if (flag)
			{
				bool flag2 = false;
				if (boatyardguy != null)
				{
					if (!boatyardguy.BoatYardmanz.personalTextBox.textbox.paragraph.ParagraphIsComplete)
					{
						boatyardguy.BoatYardmanz.personalTextBox.textbox.AutoCompleteParagraph();
					}
					else if (!Exiting && flag)
					{
						flag2 = true;
						boatyardguy.BoatYardmanz.StopTalkingAndCloseTextBox(instantClose: true);
					}
				}
				else if (!recruitguy.RecruitGuymanz.personalTextBox.textbox.paragraph.ParagraphIsComplete)
				{
					recruitguy.RecruitGuymanz.personalTextBox.textbox.AutoCompleteParagraph();
				}
				else if (!Exiting && flag)
				{
					flag2 = true;
					recruitguy.RecruitGuymanz.StopTalkingAndCloseTextBox(instantClose: true);
				}
				if (flag2)
				{
					fade.BeginFade(FadeToBlack: false);
					Exiting = true;
				}
			}
		}
		fade.UpdateScreenFade(DeltaTime);
		player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
		player.player.touchinput.DragVectorThisFrame = Vector2.Zero;
		player.inputmap.ConsumBackButton();
		if (Exiting && fade.FadeFromBlackComplete)
		{
			TipTextActive = false;
		}
	}

	public void dRAWShopHintTextManager(SpriteBatch pointspritebatch)
	{
		fade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
	}
}
