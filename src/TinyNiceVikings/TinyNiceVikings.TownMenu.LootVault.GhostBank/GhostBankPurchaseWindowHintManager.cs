using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.TownMenu.LootVault.GhostBank;

internal class GhostBankPurchaseWindowHintManager
{
	private GameObject darkOverlay;

	private List<string> hintStrings;

	private int currHintLineNumber;

	private ValkyrieWithTextBox hintValkyrie;

	public bool IsActive { get; private set; }

	public GhostBankPurchaseWindowHintManager()
	{
		hintStrings = new List<string>();
		hintStrings.Add(Localization.GetText(2134));
		hintStrings.Add(Localization.GetText(2135));
		hintStrings.Add(Localization.GetText(2136));
		hintValkyrie = new ValkyrieWithTextBox(string.Empty, new Vector2(1224f, -200f), new Vector2(1224f, -200f), SpeechDirection.RIGHT, Vector2.Zero);
		darkOverlay = new GameObject();
		darkOverlay.DrawRect = Game1.WHitePixelRect;
		darkOverlay.vLocation.X = Sengine.ReferenceScreenRes.X * 0.5f;
		darkOverlay.vLocation.Y = Sengine.ReferenceScreenRes.Y * 0.5f;
		darkOverlay.SetDrawOriginToCentre();
		darkOverlay.SetAllColours(0f, 0f, 0f);
		darkOverlay.SetAlpha(0f);
		currHintLineNumber = -1;
		IsActive = false;
	}

	public void Start()
	{
		darkOverlay.fTargetAlpha = 0.6f;
		darkOverlay.fAlphaTransitionTime = 0.3f;
		hintValkyrie = new ValkyrieWithTextBox(string.Empty, new Vector2(1224f, -200f), new Vector2(1224f, -200f), SpeechDirection.RIGHT, Vector2.Zero);
		hintValkyrie.SetTargetAndText(hintStrings[0], SpeechDirection.RIGHT, new Vector2(100f, 0f), new Vector2(Sengine.ReferenceScreenRes.X * 0.3f, Sengine.ReferenceScreenRes.Y * 0.5f));
		currHintLineNumber = 0;
		IsActive = true;
		MenuPositionHandler.BlockMenuDrag = true;
	}

	public void UpdateGhostBankPurchaseWindowHintManager(float _deltaTime, Player _player)
	{
		darkOverlay.UpdateColours(_deltaTime);
		bool flag = hintValkyrie.UpdateValkyrieWithTextBox(_deltaTime);
		if (!IsActive)
		{
			return;
		}
		if (_player.player.touchinput.MultiTouchTapArray[0].X > 0f)
		{
			_player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
			if (hintValkyrie.AutoCompletText())
			{
				currHintLineNumber++;
				if (currHintLineNumber >= hintStrings.Count)
				{
					hintValkyrie.FlyOff();
					darkOverlay.fTargetAlpha = 0f;
					darkOverlay.fAlphaTransitionTime = 0.3f;
				}
				else
				{
					hintValkyrie.SetTargetAndText(hintStrings[currHintLineNumber], SpeechDirection.RIGHT, new Vector2(100f, 0f), new Vector2(Sengine.ReferenceScreenRes.X * 0.3f, Sengine.ReferenceScreenRes.Y * 0.5f));
				}
			}
		}
		if (currHintLineNumber >= hintStrings.Count && flag && darkOverlay.fAlpha < 1E-45f)
		{
			IsActive = false;
			MenuPositionHandler.BlockMenuDrag = false;
		}
	}

	public void DrawGhostBankPurchaseWindowHintManager(SpriteBatch _targetSpriteBatch)
	{
		if (darkOverlay.fAlpha > 0f)
		{
			darkOverlay.Draw(_targetSpriteBatch, AssetContainer.SpriteSheet, Vector2.Zero, new Vector2(Sengine.ReferenceScreenRes.X, Sengine.ReferenceScreenRes.Y));
		}
		hintValkyrie.DrawValkyrieWithTextBox(_targetSpriteBatch);
	}
}
