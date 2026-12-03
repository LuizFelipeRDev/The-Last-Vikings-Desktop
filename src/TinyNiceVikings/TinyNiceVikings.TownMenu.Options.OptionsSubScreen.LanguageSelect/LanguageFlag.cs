using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Localization;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.LanguageSelect;

internal class LanguageFlag : GameObject
{
	private static GameObject SelectionGlow;

	private static GameObject MouseOverObject;

	private Vector2 SelectionScale;

	private Vector2 MouseOverScale;

	private bool MouseOver;

	private bool IsSelected;

	public Language thislanguage;

	private bool IsSelectedLanguage;

	private GameObject UKFlag;

	private float UKFlagPulse;

	public LerpHandler_Float lerper;

	public LanguageFlag(Language _language, Language PlayerCurrentLanguage, int INDEX)
	{
		thislanguage = _language;
		DrawRect = Game1.WHitePixelRect;
		IsSelectedLanguage = thislanguage == PlayerCurrentLanguage;
		switch (_language)
		{
		case Language.English:
			DrawRect = new Rectangle(589, 453, 52, 37);
			UKFlag = new GameObject();
			UKFlag.DrawRect = new Rectangle(536, 453, 52, 37);
			UKFlag.SetDrawOriginToCentre();
			if (!IsSelectedLanguage)
			{
				UKFlag.SetAllColours(0.5f, 0.5f, 0.5f);
			}
			break;
		case Language.Japanese:
			DrawRect = new Rectangle(643, 453, 52, 37);
			break;
		case Language.Russian:
			DrawRect = new Rectangle(429, 453, 52, 37);
			break;
		default:
			DrawRect = new Rectangle(589, 453, 52, 37);
			break;
		}
		SetDrawOriginToCentre();
		scale = 2f;
		if (UKFlag != null)
		{
			UKFlag.scale = scale;
		}
		if (SelectionGlow == null)
		{
			SelectionGlow = new GameObject();
			SelectionGlow.DrawRect = Game1.WHitePixelRect;
			SelectionGlow.SetDrawOriginToCentre();
			MouseOverObject = new GameObject();
			MouseOverObject.DrawRect = Game1.WHitePixelRect;
			MouseOverObject.SetDrawOriginToCentre();
			MouseOverScale = new Vector2((float)DrawRect.Width * scale, (float)DrawRect.Height * scale);
			MouseOverObject.SetAlpha(0.7f);
		}
		if (!IsSelectedLanguage)
		{
			SetAllColours(0.5f, 0.5f, 0.5f);
		}
		MouseOverScale = new Vector2((float)DrawRect.Width * scale, (float)DrawRect.Height * scale);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1f, 0f, 3f);
		lerper.SetDelay((float)INDEX * 0.1f);
	}

	public bool GetSelected()
	{
		return IsSelectedLanguage;
	}

	public void Select(bool Select)
	{
		IsSelectedLanguage = Select;
		float num = 0.5f;
		if (IsSelectedLanguage)
		{
			num = 1f;
		}
		if (UKFlag != null)
		{
			UKFlag.SetAllColours(num, num, num);
		}
		SetAllColours(num, num, num);
	}

	public void Exit(int INDEX)
	{
		lerper.SetLerp(SetStartingSize: true, 0f, 1f, 3f);
	}

	public bool UpdateLanguageFlag(Player player, float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		if (UKFlag != null)
		{
			UKFlagPulse -= DeltaTime;
			if (UKFlagPulse < 0f)
			{
				if (UKFlag.fAlpha == 0f)
				{
					UKFlag.SetAlpha(AlphaTargetOnly: true, 0.5f, 0f, 1f);
				}
				else
				{
					UKFlag.SetAlpha(AlphaTargetOnly: true, 0.5f, 0f, 0f);
				}
				UKFlagPulse = 3f;
			}
			UKFlag.UpdateColours(DeltaTime);
		}
		if (lerper.Value == 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, scale, DrawRect.Width, DrawRect.Height, player.player.touchinput.ReleaseTapArray[0]))
		{
			return true;
		}
		return false;
	}

	public void DrawLanguageFlag(Vector2 Offset)
	{
		Offset.X += lerper.Value * 1024f;
		Draw(AssetContainer.pointspritebatch, AssetContainer.UISheetThree, Offset);
		if (UKFlag != null)
		{
			UKFlag.Draw(AssetContainer.pointspritebatch, AssetContainer.UISheetThree, Offset + vLocation);
		}
		if (MouseOver)
		{
			MouseOverObject.Draw(AssetContainer.pointspritebatch, AssetContainer.SpriteSheet, Offset, MouseOverScale * Sengine.ScreenRatioUpwardsMultiplier);
		}
	}
}
