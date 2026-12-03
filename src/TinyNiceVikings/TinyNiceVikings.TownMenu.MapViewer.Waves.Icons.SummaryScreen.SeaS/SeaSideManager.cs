using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.NotFoundS;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.SeaS;

internal class SeaSideManager
{
	private S_Heading heading;

	private Vector2 CentrePoint;

	private DescriptionLB description;

	private bool UsingDescription;

	private BattleButton battlebutton;

	private CheckPointIcon checkpointicon;

	private BarricadeHealth barricadehealth;

	private RareFindsFrame rarefindsicon;

	private bool SkipDrawChackpoint;

	private bool DrawInCentre_AndBlockHealthAndFinds;

	public SeaSideManager(float WidthOfFrameWithoutHeading, Player player, RELICSTATUS relicstatus, RelicStatus relicstatusclass, bool IsSeaCheckPoint, bool ChainIsBroken, int TownID, int Wave, int StaminaCost, bool _IsBlockingLandBattleDraw, ref HSData hsdata)
	{
		SkipDrawChackpoint = false;
		DrawInCentre_AndBlockHealthAndFinds = _IsBlockingLandBattleDraw;
		heading = new S_Heading(LandBattle: false, WidthOfFrameWithoutHeading);
		CentrePoint = new Vector2((0f - WidthOfFrameWithoutHeading) * 0.25f, 0f);
		if (DrawInCentre_AndBlockHealthAndFinds)
		{
			CentrePoint.X = 0f;
			heading.vLocation.X = 0f;
		}
		UsingDescription = false;
		string textForSeaBattleDescription = SeaTextGetter.GetTextForSeaBattleDescription(relicstatusclass, out UsingDescription, ChainIsBroken, IsSeaCheckPoint);
		description = new DescriptionLB(textForSeaBattleDescription);
		if (TownID == 0 && Wave == 0)
		{
			ChainIsBroken = false;
		}
		battlebutton = new BattleButton(IsForSeaBattle: true, player, relicstatusclass, IsSeaCheckPoint, ChainIsBroken, StaminaCost, _DrawStamina: true, DrawInCentre_AndBlockHealthAndFinds);
		checkpointicon = new CheckPointIcon(ChainIsBroken, IsSeaCheckPoint);
		barricadehealth = new BarricadeHealth(relicstatusclass, TownID, Wave);
		rarefindsicon = new RareFindsFrame(TownID, Wave, player, IsLandBattle: false, DrawAtNormalBrightness: true, ref hsdata);
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.GoToFirstLandBattle)
		{
			battlebutton.SetGreyedOut();
			heading.Darken();
			DrawInCentre_AndBlockHealthAndFinds = false;
			SkipDrawChackpoint = true;
			battlebutton.DrawStamina = false;
		}
	}

	public void UpdateSeaSideManager(float DeltaTime, Vector2 Offset, Player player, out bool PressedPlay, ref bool IsForAds)
	{
		description.UpdateDescription(DeltaTime);
		Offset += CentrePoint;
		description.UpdateDescription(DeltaTime);
		PressedPlay = battlebutton.UpdateBattleButton(player, Offset, DeltaTime);
		if (PressedPlay && battlebutton.IsForAds)
		{
			IsForAds = true;
		}
		rarefindsicon.UpdateRareFindsFrame(DeltaTime);
		checkpointicon.UpdateCheckPointIcon(DeltaTime);
		if (barricadehealth != null)
		{
			barricadehealth.UpdateBarricadeHealth(DeltaTime);
		}
		description.Darken();
	}

	public void DRawSeaSideManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		heading.DrawS_Heading(pointspritebatch, Offset);
		Offset += CentrePoint;
		description.DrawDescription(pointspritebatch, Offset);
		if (!battlebutton.IsForAds && !SkipDrawChackpoint)
		{
			checkpointicon.DrawCheckPointIcon(pointspritebatch, Offset);
		}
		if (!DrawInCentre_AndBlockHealthAndFinds)
		{
			if (barricadehealth != null)
			{
				barricadehealth.DrawBarricadeHealth(pointspritebatch, Offset);
			}
			rarefindsicon.DrawRareFindsFrame(pointspritebatch, Offset);
		}
		battlebutton.DrawBattleButton(pointspritebatch, Offset);
	}
}
