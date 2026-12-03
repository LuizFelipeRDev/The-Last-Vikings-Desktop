using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using SEngine;
using TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;

namespace TinyNiceVikings.LandBattles.igc.IGCHan;

internal class IGC_Handler
{
	private IGCState igcstate;

	private int TextBeingSaid;

	private List<string> texttosay;

	private bool IsFinished;

	private bool HasReturnedDone;

	private bool IsLerping;

	private LerpHandler_Float lerper;

	private float WaitTimer;

	private Vector2 OffsetForTextBoxSet;

	private string LineLength;

	public IGC_Handler(Character cutsceneguy, List<string> _texttosay, LandBattleEnemyUnit unittype, bool _IsShortLine)
	{
		LineLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
		if (_IsShortLine)
		{
			LineLength = "XXXXXXXXXXXXXXXXXXX";
		}
		texttosay = _texttosay;
		igcstate = IGCState.WalkingToPosition;
		TextBeingSaid = 0;
		IsFinished = false;
		HasReturnedDone = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1f, 1.3f, 3f);
		OffsetForTextBoxSet = Vector2.Zero;
		if (unittype == LandBattleEnemyUnit.HorusWithHorses)
		{
			OffsetForTextBoxSet = new Vector2(150f, 0f);
		}
	}

	public bool UpdateIGC_Handler(Character cutsceneguy, float DeltaTime, Player player)
	{
		cutsceneguy.UpdateCharacter(DeltaTime);
		WaitTimer += DeltaTime;
		if (igcstate == IGCState.WalkingToPosition && cutsceneguy.vLocation.X == cutsceneguy.TargetLocation.X && WaitTimer > 0.5f)
		{
			igcstate = IGCState.Speaking;
			DoNextParagraph(cutsceneguy);
		}
		if (igcstate == IGCState.Speaking)
		{
			lerper.UpdateLerpHandler(DeltaTime * 0.3f);
			Sengine.TargetWorldOriginandScale.Z = lerper.Value;
			Sengine.WorldOriginandScale.Z = lerper.Value;
			if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
			{
				if (cutsceneguy.personalTextBox.textbox.paragraph.ParagraphIsComplete)
				{
					DoNextParagraph(cutsceneguy);
				}
				else
				{
					cutsceneguy.personalTextBox.textbox.paragraph.AutoCompleteParagraph();
				}
			}
			if (IsFinished)
			{
				igcstate = IGCState.Exiting_WaitingForCamera;
				lerper.SetLerp(SetStartingSize: false, 1f, 1f, 3f);
			}
		}
		if (igcstate == IGCState.Exiting_WaitingForCamera)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			Sengine.TargetWorldOriginandScale.Z = lerper.Value;
			Sengine.WorldOriginandScale.Z = lerper.Value;
			if (lerper.Value == 1f && !HasReturnedDone)
			{
				HasReturnedDone = true;
				return true;
			}
		}
		return false;
	}

	private void DoNextParagraph(Character cutsceneguy)
	{
		if (TextBeingSaid < texttosay.Count)
		{
			cutsceneguy.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.LEFT, AssetContainer.TextBoxTextSize, texttosay[TextBeingSaid], OffsetForTextBoxSet, LineLength);
			TextBeingSaid++;
			IsFinished = false;
		}
		else
		{
			cutsceneguy.StopTalkingAndCloseTextBox(instantClose: true);
			IsFinished = true;
		}
	}

	public void DrawIGC_Handler(Character cutsceneguy, SpriteBatch pointspritebatch)
	{
		cutsceneguy.DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.RevisedPixelFont, Vector2.Zero);
	}
}
