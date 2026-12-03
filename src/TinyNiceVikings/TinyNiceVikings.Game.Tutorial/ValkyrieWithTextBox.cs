using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Game.Tutorial.TeachRowing;

namespace TinyNiceVikings.Game.Tutorial;

internal class ValkyrieWithTextBox : AnimatedGameObject
{
	private LerpHandler_Vector2 lerper;

	private DualSinOscillator osci;

	private FlyingLady flyinglady;

	public bool BlockUpdate;

	private ValkyriesTextBox valkrietextbox;

	public bool LerpingOff;

	private Vector2 Default_ExtraOffsetForTextBox;

	public ValkyrieWithTextBox(string WhatSheWillSay, Vector2 Origin, Vector2 TargetPosition, SpeechDirection speechdirection, Vector2 _ExtraOffsetForTextBox, bool LongerText = false)
	{
		Default_ExtraOffsetForTextBox = _ExtraOffsetForTextBox;
		LerpingOff = false;
		BlockUpdate = false;
		lerper = new LerpHandler_Vector2();
		lerper.SetLerp(SetStartingSize: true, Origin, TargetPosition, 1f);
		osci = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f);
		flyinglady = new FlyingLady();
		valkrietextbox = new ValkyriesTextBox(WhatSheWillSay, speechdirection, _ExtraOffsetForTextBox, LongerText);
	}

	public void SetTargetAndText(string WhatSheWillSay, SpeechDirection speechdirection, Vector2 _ExtraOffsetForTextBox, Vector2 TargetLocation)
	{
		valkrietextbox = new ValkyriesTextBox(WhatSheWillSay, speechdirection, _ExtraOffsetForTextBox, LongerText: false);
		lerper.SetLerp(SetStartingSize: false, Vector2.Zero, TargetLocation, 1f);
	}

	public void SetNewText(string WhatSheWillSay, SpeechDirection speechdirection)
	{
		valkrietextbox = new ValkyriesTextBox(WhatSheWillSay, speechdirection, Default_ExtraOffsetForTextBox, LongerText: false);
	}

	public void FlyOff()
	{
		LerpingOff = true;
		lerper.SetLerp(SetStartingSize: false, Vector2.Zero, new Vector2(600f, -200f), 3f, ForceResetSpeed: true);
		valkrietextbox.Deactivate();
	}

	public void FlyIn(string whatshewillsay, SpeechDirection speechdirection, Vector2 Origin, Vector2 TargetPosition)
	{
		LerpingOff = true;
		lerper.SetLerp(SetStartingSize: true, Origin, TargetPosition, 1f);
		SetNewText(whatshewillsay, speechdirection);
		valkrietextbox.Activate();
	}

	public bool AutoCompletText()
	{
		bool result;
		if (valkrietextbox.speechBubble.textbox.paragraph.ParagraphIsComplete)
		{
			result = true;
		}
		else
		{
			result = false;
			valkrietextbox.speechBubble.textbox.paragraph.AutoCompleteParagraph();
		}
		return result;
	}

	public bool IsTextComplete()
	{
		return valkrietextbox.speechBubble.textbox.paragraph.ParagraphIsComplete;
	}

	public bool UpdateValkyrieWithTextBox(float DeltaTime)
	{
		bool result = false;
		if (!BlockUpdate)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			if (!valkrietextbox.Active && !LerpingOff && (lerper.Value - lerper.TargetValue).Length() < 10f)
			{
				valkrietextbox.Activate();
			}
			osci.UpdateDualSinOscillator(DeltaTime);
			flyinglady.UpdateFlyingLady(DeltaTime);
			if (LerpingOff && lerper.Value.Y < -100f)
			{
				result = true;
			}
			valkrietextbox.UpdateValkyriesTextBox(DeltaTime);
		}
		return result;
	}

	public void DrawValkyrieWithTextBox(SpriteBatch pointspritebatch)
	{
		DrawValkyrieWithTextBox(pointspritebatch, Vector2.Zero);
	}

	public void DrawValkyrieWithTextBox(SpriteBatch pointspritebatch, Vector2 ExtraOffset, bool UseOscialtorForDraw = true)
	{
		flyinglady.DrawFlyingLady(pointspritebatch, ExtraOffset + lerper.Value + osci.CurrentOffset * 10f);
		Vector2 vector = Vector2.Zero;
		if (UseOscialtorForDraw)
		{
			vector = osci.CurrentOffset * 3f;
		}
		valkrietextbox.DrawValkyriesTextBox(lerper.Value + vector + flyinglady.vLocation + ExtraOffset, pointspritebatch);
	}
}
