using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.PVPRaid.BattleScreen.NemesisBattle;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;

internal class NemesisHUD
{
	private DarkeBar darkbar;

	private int PhaseOfIntro;

	private bool Active;

	private NemesisLogo nemesislogo;

	private LostStuffDisplay loststuffdisplay;

	public NemesisHUD()
	{
		darkbar = new DarkeBar();
	}

	public void Activate(NemesisInventoryManager nemesisinventory)
	{
		if (!Active)
		{
			Active = true;
			nemesislogo = new NemesisLogo();
			loststuffdisplay = new LostStuffDisplay(nemesisinventory);
		}
	}

	public bool UpdateNemesisHUD(float DeltaTime, Player player)
	{
		bool result = false;
		if (Active)
		{
			darkbar.UpdateDarkeBar(DeltaTime, ref PhaseOfIntro);
			if (nemesislogo.UpdateNemesisLogo(DeltaTime, player))
			{
				darkbar.LerpOff();
				loststuffdisplay.Activate();
			}
			result = loststuffdisplay.UpdateLostStuffDisplay(DeltaTime, player);
		}
		return result;
	}

	public void PreDrawNemesisHUD(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			darkbar.DrawDarkeBar(pointspritebatch, Vector2.Zero);
			nemesislogo.DrawNemesisLogo(pointspritebatch);
		}
	}

	public void DrawNemesisHUD(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			loststuffdisplay.DrawLostStuffDisplay(pointspritebatch);
		}
	}
}
