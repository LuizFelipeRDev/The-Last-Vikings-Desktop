using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using SEngine.Localization;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.RecruitsLostOrGained;

internal class RecruitsHeading
{
	private enum RecruitState
	{
		witingtoshowdeath,
		showingdeath,
		StartSpawningNewRecruits,
		SpawningNewRecruits,
		complete
	}

	private RecruitState recruitstate;

	private int StartingCharacterCount;

	private int AfterSpawnCount;

	private int AfterDeathCount;

	private PixelCharacterHandler pixelcharactermanager;

	private float MasterTimer;

	private bool DrawStartingArmyString;

	private bool DrawUnitsLostString;

	private bool DrawnewUnitsFoundString;

	private string UnitsInBaseCampString;

	private string UnitsLostString;

	private string UnitsFoundString;

	private GameObject textobj;

	private PopLerper Line1ScaleMultiplier;

	private PopLerper Line2ScaleMultilplier;

	private int ExtraPeopleForDrawing;

	public RecruitsHeading(Player player)
	{
		Line1ScaleMultiplier = new PopLerper();
		Line2ScaleMultilplier = new PopLerper();
		textobj = new GameObject();
		textobj.vLocation = new Vector2(512f, 200f);
		textobj.SetAllColours(ColourData.GoldTextColour);
		UnitsInBaseCampString = Localization.GetText(1530);
		UnitsLostString = Localization.GetText(1531);
		UnitsFoundString = Localization.GetText(1532);
		DrawStartingArmyString = false;
		DrawUnitsLostString = false;
		DrawnewUnitsFoundString = false;
		StartingCharacterCount = player.playerarmy.getCurrentTotalUnitsInBaseCamp();
		ExtraPeopleForDrawing = 0;
		if (StartingCharacterCount > 50)
		{
			ExtraPeopleForDrawing = StartingCharacterCount - 50;
			StartingCharacterCount = 50;
		}
		recruitstate = RecruitState.witingtoshowdeath;
		AfterDeathCount = StartingCharacterCount - (RaidCharacterManager.ArmyUnitsAtStartOfBattle - RaidCharacterManager.ArmyUnitsAlive);
		AfterSpawnCount = AfterDeathCount + RaidCharacterManager.RecruitGachaCount;
		DrawStartingArmyString = true;
		pixelcharactermanager = new PixelCharacterHandler(player, StartingCharacterCount, AfterDeathCount, AfterSpawnCount, RaidCharacterManager.RecruitGachaCount);
		player.playerarmy.AddUnitToArmy(RaidCharacterManager.RecruitGachaCount);
		RaidCharacterManager.RecruitGachaCount = 0;
		RaidCharacterManager.ArmyUnitsAtStartOfBattle = 0;
		RaidCharacterManager.ArmyUnitsAlive = 0;
	}

	public void UpdateRecruitsHeading(float DeltaTime)
	{
		if (recruitstate == RecruitState.witingtoshowdeath)
		{
			MasterTimer += DeltaTime;
			if (MasterTimer > 0.8f)
			{
				DrawUnitsLostString = true;
				if (Line1ScaleMultiplier.HasCompleted)
				{
					MasterTimer = 0f;
					recruitstate = RecruitState.showingdeath;
					pixelcharactermanager.StartDeath();
				}
			}
		}
		if (recruitstate == RecruitState.showingdeath && pixelcharactermanager.KillingIsComplete)
		{
			MasterTimer = 0f;
			recruitstate = RecruitState.StartSpawningNewRecruits;
		}
		if (recruitstate == RecruitState.StartSpawningNewRecruits && pixelcharactermanager.KillingIsComplete)
		{
			MasterTimer += DeltaTime;
			if (MasterTimer > 0.8f)
			{
				DrawnewUnitsFoundString = true;
				if (Line2ScaleMultilplier.HasCompleted)
				{
					pixelcharactermanager.StartSpawningNewRecruits();
					recruitstate = RecruitState.SpawningNewRecruits;
				}
			}
		}
		if (recruitstate != RecruitState.SpawningNewRecruits || pixelcharactermanager.NewRecruitsFinishedSpawning)
		{
		}
		pixelcharactermanager.UpdatePixelCharacterHandler(DeltaTime);
		if (DrawUnitsLostString)
		{
			Line1ScaleMultiplier.OnUpdate(DeltaTime);
		}
		if (DrawnewUnitsFoundString)
		{
			Line2ScaleMultilplier.OnUpdate(DeltaTime);
		}
	}

	public void DrawRecruitsHeading(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		float num = 0f;
		if (DrawStartingArmyString)
		{
			TextFunctions.DrawJustifiedText(UnitsInBaseCampString + (pixelcharactermanager.StaringCounter + ExtraPeopleForDrawing - pixelcharactermanager.DeadGuysDrawCounter + pixelcharactermanager.newguysspawncounter), 6f, textobj.vLocation + new Vector2(0f, 0f) + Offset, textobj.GetColour(), textobj.fAlpha, AssetContainer.PixelFont, pointspritebatch);
			num = 80f;
		}
		if (DrawUnitsLostString)
		{
			TextFunctions.DrawJustifiedText(UnitsLostString + pixelcharactermanager.DeadGuysDrawCounter, 4f * Line1ScaleMultiplier.CurrentValue, textobj.vLocation + new Vector2(0f, num) + Offset, textobj.GetColour(), textobj.fAlpha, AssetContainer.PixelFont, pointspritebatch);
			num += 50f;
		}
		if (DrawnewUnitsFoundString)
		{
			TextFunctions.DrawJustifiedText(UnitsFoundString + pixelcharactermanager.newguysspawncounter, 4f * Line2ScaleMultilplier.CurrentValue, textobj.vLocation + new Vector2(0f, num) + Offset, textobj.GetColour(), textobj.fAlpha, AssetContainer.PixelFont, pointspritebatch);
			num += 50f;
		}
		pixelcharactermanager.DrawPixelCharacterHandler(pointspritebatch, Offset);
	}
}
