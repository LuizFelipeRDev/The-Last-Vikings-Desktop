using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.AttackFullscreenBlackOut;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.BarrysStuff;

internal class BarrysSTuffManager
{
	private BlackOut blackout;

	private bool Exiting;

	private UITextButton backbutton;

	private Vector2 SidewaysOffset;

	private LerpHandler_Float lerper;

	private ResourceGachaDisplay resources;

	private HerosAndSTuff heroesandstuff;

	public bool HasResourceChoice;

	public LootType ChosenResource;

	public BarrysSTuffManager(int GachaIndex, Player player, bool ChooseResource = false)
	{
		blackout = new BlackOut();
		backbutton = ButtonGetter.GetBackButton();
		blackout.SetAlpha(AlphaTargetOnly: false, 0.3f, 0f, 0.9f);
		blackout.SetAllColours(0f, 0f, 0f);
		SidewaysOffset = Vector2.Zero;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1f, 0f, 3f);
		SidewaysOffset.X = lerper.Value * 512f;
		if (GachaIndex == 2)
		{
			heroesandstuff = new HerosAndSTuff(player);
		}
		else
		{
			resources = new ResourceGachaDisplay(GachaIndex == 1, ChooseResource && GachaIndex == 0);
		}
	}

	public bool UpdateBarrysSTuffManager(float DeltaTime, Player player)
	{
		if (heroesandstuff != null)
		{
			heroesandstuff.UpdteHerosAndSTuff(player, DeltaTime);
		}
		else
		{
			LootType? picked = resources.UpdateResourceGachaDisplay(DeltaTime, player);
			if (picked.HasValue && !Exiting)
			{
				ChosenResource = picked.Value;
				HasResourceChoice = true;
				BeginExit();
			}
		}
		blackout.UpdateColours(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
		SidewaysOffset.X = lerper.Value * 512f;
		if (!Exiting && blackout.fAlpha == blackout.fTargetAlpha && backbutton.IsClicked(player.player.touchinput, SidewaysOffset))
		{
			BeginExit();
		}
		if (Exiting && blackout.fAlpha == blackout.fTargetAlpha)
		{
			return true;
		}
		return false;
	}

	private void BeginExit()
	{
		Exiting = true;
		if (resources != null)
		{
			resources.Exit();
		}
		else
		{
			heroesandstuff.Exit();
		}
		blackout.SetAlpha(AlphaTargetOnly: true, 0.3f, 1f, 0f);
		lerper.SetLerp(SetStartingSize: false, -1f, -1f, 3f, ForceResetSpeed: true);
	}

	public void DrawBarrysSTuffManager(SpriteBatch pointspritebatch)
	{
		blackout.DrawBlackOut(pointspritebatch);
		if (heroesandstuff != null)
		{
			heroesandstuff.DrawHerosAndSTuff();
		}
		else
		{
			resources.DrawResourceGachaDisplay();
		}
		backbutton.DrawButton(pointspritebatch, SidewaysOffset);
	}
}
