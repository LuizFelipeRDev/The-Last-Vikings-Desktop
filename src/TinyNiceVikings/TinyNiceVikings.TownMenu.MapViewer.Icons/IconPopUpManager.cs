using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.IconPopUp;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class IconPopUpManager
{
	public bool IconPopUpIsActive = false;

	private UITiledFramebox framebox;

	public Vector2 Location;

	public Vector2 LerpOffset;

	private LerpHandler_Float lerper;

	private PopUpTitle popuptitle;

	private bool Exiting;

	private RelicStatus refd_RelicStatus;

	private IconPopUpDescription icondecription;

	private Vector2 TopOffsetForParagraph;

	public IconPopUpManager()
	{
		IconPopUpIsActive = false;
		framebox = new UITiledFramebox(5, 4, SceneData.PixelScale);
		lerper = new LerpHandler_Float();
		popuptitle = new PopUpTitle();
	}

	public void ActivateIconPopUpManager(int IcomIndex, RelicStatus relicstatus, int Wave)
	{
		refd_RelicStatus = relicstatus;
		string title = "LOST TO ODIN";
		TopOffsetForParagraph = new Vector2(0f, 80f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		string stringToWrite = " ";
		if (relicstatus.Thisrelicstatus == RELICSTATUS.DESTROYEDBYPLAYERSINKINGSHIP)
		{
			framebox = new UITiledFramebox(5, 3, SceneData.PixelScale);
			stringToWrite = "THIS RELIC WAS DESTROYED BY ODIN WHEN YOUR BOAT WAS LOST TO THE OCEAN.~~SAIL HERE AGAIN TO RECLAIM THIS PRIZE.";
			framebox = new UITiledFramebox(5, 4, SceneData.PixelScale);
		}
		else if (relicstatus.Thisrelicstatus == RELICSTATUS.HELDBYPLAYER)
		{
			framebox = new UITiledFramebox(5, 3, SceneData.PixelScale);
			if (CheckPoints.IsThisAcheckPoint(IcomIndex, Wave))
			{
				stringToWrite = "CLAIM ALL PREVIOUS RELICS TO FULLY ENABLE THIS PORT~~ONCE COMPLETE THIS CAN BE USED AS A CHECKPOINT.";
				framebox = new UITiledFramebox(5, 4, SceneData.PixelScale);
			}
			else
			{
				stringToWrite = "CLAIM ALL PREVIOUS RELICS TO FULLY ENABLE THIS PORT";
				framebox = new UITiledFramebox(5, 3, SceneData.PixelScale);
			}
		}
		else if (relicstatus.Thisrelicstatus == RELICSTATUS.NOTHELD)
		{
			title = "NOT HELD";
			if (CheckPoints.IsThisAcheckPoint(IcomIndex, Wave))
			{
				stringToWrite = "SAIL TO THIS AREA TO CLAIM THIS RELIC FOR THE FIRST TIME!~ONCE TAKEN THIS CAN BE USED AS A CHECKPOINT.";
				framebox = new UITiledFramebox(5, 4, SceneData.PixelScale);
			}
			else
			{
				stringToWrite = "SAIL TO THIS AREA TO CLAIM THIS RELIC FOR THE FIRST TIME!";
				framebox = new UITiledFramebox(5, 3, SceneData.PixelScale);
			}
			TopOffsetForParagraph = new Vector2(0f, 80f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
		else if (relicstatus.Thisrelicstatus == RELICSTATUS.DESTROYEDBYOHERPLAYERINRAID)
		{
			title = "NOT HELD";
			TopOffsetForParagraph = new Vector2(0f, 80f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
		popuptitle.SetTitle(title);
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f, ForceResetSpeed: true);
		LerpOffset = new Vector2(lerper.Value, 0f);
		IconPopUpIsActive = true;
		Exiting = false;
		icondecription = new IconPopUpDescription(stringToWrite, Vector2.Zero);
	}

	public void UpdateIconPopUpManager(float DeltaTime, Player player)
	{
		if (!IconPopUpIsActive)
		{
			return;
		}
		icondecription.UpdateIconPopUpDescription();
		lerper.UpdateLerpHandler(DeltaTime);
		LerpOffset = new Vector2(lerper.Value, 0f);
		if (!Exiting)
		{
			if (lerper.Value == lerper.TargetValue && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
			{
				Exiting = true;
				lerper.SetLerp(SetStartingSize: false, 0f, 1400f, 3f, ForceResetSpeed: true);
			}
		}
		else if (lerper.Value > 1024f)
		{
			IconPopUpIsActive = false;
		}
	}

	public void DrawIconPopUpManager(SpriteBatch pointspritebatch)
	{
		if (IconPopUpIsActive)
		{
			Location = new Vector2(512f, 400f);
			framebox.DrawFramebox(pointspritebatch, Location + LerpOffset);
			Vector2 vector = Location + new Vector2(0f, (framebox.GetTopLeftScreenPos().Y - framebox.GetBottomRightScreenPos().Y) * 0.5f);
			popuptitle.DrawPopUpTitle(vector + LerpOffset, pointspritebatch);
			icondecription.DRawIconPopUpDescription(pointspritebatch, LerpOffset + vector + TopOffsetForParagraph);
		}
	}
}
