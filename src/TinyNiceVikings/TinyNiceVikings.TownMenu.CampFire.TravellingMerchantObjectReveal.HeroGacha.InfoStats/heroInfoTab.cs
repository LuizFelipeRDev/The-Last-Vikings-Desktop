using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.InfoStats;

internal class heroInfoTab
{
	public bool ScreenIsBlocked;

	private LerpHandler_Float lerper;

	private BlackScreen blackscreen;

	public Vector2 Offset;

	private GiantHero gianthero;

	private BackGroundForTab backgroundtab;

	private bool Exiting;

	private HeroDescription textdescription;

	private HeroStatBars herostatusbars;

	private IAPInfo iapinfo;

	public heroInfoTab(HEROTYPE herotype, int AscensionLevel, Player player, int EvolutionLevel)
	{
		Exiting = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		Offset = new Vector2(lerper.Value, 0f);
		blackscreen = new BlackScreen(FullOpacity: false);
		ScreenIsBlocked = false;
		gianthero = new GiantHero(herotype);
		backgroundtab = new BackGroundForTab(herotype);
		textdescription = new HeroDescription(herotype, player);
		herostatusbars = new HeroStatBars(herotype, AscensionLevel, EvolutionLevel);
		iapinfo = new IAPInfo(herotype, player, AscensionLevel);
	}

	public bool UpdateheroInfoTab(float DeltaTime, Player player, out bool StartedExit)
	{
		StartedExit = false;
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, 0f);
		if (lerper.Value == 0f)
		{
			ScreenIsBlocked = true;
		}
		else
		{
			ScreenIsBlocked = false;
		}
		if (lerper.Value == 0f && !Exiting && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			Exiting = true;
			StartedExit = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 1100f, 3f, ForceResetSpeed: true);
		}
		player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
		if (Exiting && lerper.Value > 1024f)
		{
			result = true;
		}
		return result;
	}

	public void DrawheroInfoTab(SpriteBatch pointspritebatch, Vector2 _Offset)
	{
		Offset = _Offset;
		backgroundtab.DrawBackGroundForTab(Offset, pointspritebatch);
		gianthero.DrawGiantHero(pointspritebatch, Offset);
		textdescription.DrawHeroDescription(pointspritebatch, Offset);
		herostatusbars.DrawHeroStatBars(pointspritebatch, Offset);
		iapinfo.DrawIAPInfo(pointspritebatch, Offset);
	}
}
