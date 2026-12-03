using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Iap;

internal class PurchaseOverlay : GameObject
{
	private bool PurchasingIsActive;

	private string Text;

	private string tripledots;

	private float Timer;

	private int Cnt;

	private bool IsComplete;

	private GameObject textobj;

	private float BackTimer;

	private UITextButton backbutton;

	private LerpHandler_Float lerper;

	private bool CanGoBack;

	private bool AutoExiting;

	public PurchaseOverlay()
	{
		DrawRect = Game1.WHitePixelRect;
		SetAllColours(Vector3.Zero);
		Text = "P";
		tripledots = "";
		SetAlpha(0.7f);
		textobj = new GameObject();
		textobj.scale = 4f;
		textobj.vLocation = new Vector2(780f, 700f);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -512f, 0f, 3f);
		CanGoBack = false;
		Reset();
	}

	public bool IsPurchaseActiave()
	{
		return PurchasingIsActive;
	}

	public void StartPurchase()
	{
		Reset();
		textobj.vLocation = new Vector2(780f, 700f);
		PurchasingIsActive = true;
	}

	private void Reset()
	{
		PurchasingIsActive = false;
		BackTimer = 0f;
		Timer = 0f;
		IsComplete = false;
		Text = Localization.GetText(727);
		textobj.SetAllColours(1f, 1f, 1f);
		AutoExiting = false;
		CanGoBack = false;
	}

	public void EndPPurchase(bool WasSuccess)
	{
		AutoExiting = true;
		IsComplete = true;
		Timer = 1f;
		Text = Localization.GetText(728);
		textobj.SetColoursToXNAColours(TargetColoursOnly: false, Color.GreenYellow);
		if (!WasSuccess)
		{
			Text = Localization.GetText(729);
			textobj.SetColoursToXNAColours(TargetColoursOnly: false, Color.Red);
		}
		textobj.vLocation.X = 600f;
	}

	public void UpdatePurchaseOverlay(Player player, float DeltaTime)
	{
		if (!PurchasingIsActive)
		{
			return;
		}
		if (!AutoExiting)
		{
			Timer -= DeltaTime;
			if (Timer < 0f)
			{
				if (IsComplete)
				{
					PurchasingIsActive = false;
				}
				else
				{
					Timer = 0.2f;
					if (Cnt == 0)
					{
						tripledots = "";
					}
					else if (Cnt == 1)
					{
						tripledots = ".";
					}
					else if (Cnt == 2)
					{
						tripledots = "..";
					}
					else if (Cnt == 3)
					{
						tripledots = "...";
					}
					else if (Cnt == 4)
					{
						tripledots = "  ";
						Timer = 0.1f;
					}
					Cnt++;
					if (Cnt > 4)
					{
						Cnt = 0;
					}
				}
			}
		}
		if (!AutoExiting)
		{
			if (BackTimer < 10f)
			{
				BackTimer += DeltaTime;
			}
			else
			{
				if (backbutton == null)
				{
					backbutton = ButtonGetter.GetBackButton();
				}
				CanGoBack = true;
				lerper.UpdateLerpHandler(DeltaTime);
			}
			if (CanGoBack && backbutton.IsClicked(player.player.touchinput, new Vector2(lerper.Value, 0f)))
			{
				PurchasingIsActive = false;
				Game1.iapmanager.CancelPurchase();
			}
		}
		else
		{
			Timer -= DeltaTime;
			if (Timer < 0f)
			{
				PurchasingIsActive = false;
				Reset();
			}
		}
		player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
	}

	public void DrawPurchaseOverlay(SpriteBatch pointspritebatch)
	{
		if (PurchasingIsActive)
		{
			Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, Sengine.ReferenceScreenRes);
			TextFunctions.DrawTextWithDropShadow(Text + tripledots, textobj.scale, textobj.vLocation, textobj.GetColour(), textobj.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false, ConvertToUpper: true, 1f, 0);
			if (CanGoBack)
			{
				TextFunctions.DrawJustifiedText(Localization.GetText(730), 4f, new Vector2(512f, 200f), textobj.GetColour(), textobj.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
				TextFunctions.DrawJustifiedText(Localization.GetText(731), 4f, new Vector2(512f, 250f), textobj.GetColour(), textobj.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
				backbutton.DrawButton(pointspritebatch, new Vector2(lerper.Value, 0f));
			}
		}
	}
}
