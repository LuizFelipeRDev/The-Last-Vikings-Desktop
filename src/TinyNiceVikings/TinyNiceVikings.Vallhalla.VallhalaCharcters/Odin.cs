using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters;

internal class Odin : GameObject
{
	private GameObject miniOdin;

	public Character Odincharacter;

	public OdinsBeam odinsbeam;

	private GameObject OdinWhite;

	private bool AllowDrawOdin;

	private GameObject GlowyBit;

	private float GlowyAlphaCycleSpeed;

	private bool StartSmashRelic;

	public bool SpeedUp;

	private bool TeleportingAway;

	public Odin(Vector2 MiniOdinPosition)
	{
		SpeedUp = false;
		miniOdin = new GameObject();
		miniOdin.scale = 2f;
		miniOdin.DrawRect = new Rectangle(582, 852, 10, 9);
		miniOdin.vLocation = MiniOdinPosition;
		miniOdin.bActive = true;
		miniOdin.SetAllColours(0.6f, 0.6f, 0.7f);
		miniOdin.SetDrawOriginToCentre();
		Odincharacter = new Character(new Rectangle(336, 675, 43, 29), Game1.Rnd, 3f, 500f, 2f, _WorldOffsetDraw: true);
		Odincharacter.vLocation = new Vector2(-250f, 0f);
		Odincharacter.SetTextureToUse(AssetContainer.PeopleSheet);
		Odincharacter.IsAnimating = true;
		OdinWhite = new GameObject();
		OdinWhite.DrawRect = new Rectangle(347, 585, 43, 29);
		OdinWhite.SetDrawOriginToCentre();
		OdinWhite.DrawOrigin.Y = OdinWhite.DrawRect.Height;
		OdinWhite.DrawOrigin.X = 29.5f;
		OdinWhite.scale = 3f;
		OdinWhite.vLocation = Odincharacter.vLocation;
		odinsbeam = new OdinsBeam(Odincharacter);
		GlowyBit = new GameObject();
		GlowyBit.DrawRect = new Rectangle(335, 616, 43, 29);
		GlowyBit.DrawOrigin = OdinWhite.DrawOrigin;
		GlowyBit.scale = OdinWhite.scale;
		GlowyAlphaCycleSpeed = (float)Game1.Rnd.Next(10, 20) * 0.1f;
		GlowyBit.SetAlpha(0f);
		StartSmashRelic = false;
		TeleportingAway = false;
	}

	public void SmashRelicNow()
	{
		StartSmashRelic = true;
	}

	public void UpdateOdin(bool HideMiniOdinNow, float DeltaTime, VallhallaTrophy vallhallaTrophy, Player player)
	{
		if (!AllowDrawOdin && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			SpeedUp = true;
		}
		if (StartSmashRelic)
		{
			StartSmashRelic = false;
			vallhallaTrophy.DestroyRelicNow();
		}
		if (miniOdin.bActive)
		{
			if (HideMiniOdinNow)
			{
				miniOdin.SetAlpha(AlphaTargetOnly: false, 0.3f, 1f, 0f);
			}
			miniOdin.UpdateColours(DeltaTime);
			if (miniOdin.fAlpha == 0f)
			{
				miniOdin.bActive = false;
			}
		}
		odinsbeam.UpdateOdinsBeam(DeltaTime, HideMiniOdinNow, out var TeleportOdinIn, out var _);
		if (TeleportOdinIn)
		{
			AllowDrawOdin = true;
			SpeedUp = false;
			OdinWhite.SetAlpha(AlphaTargetOnly: true, 0.2f, 1f, 0f);
		}
		if (AllowDrawOdin)
		{
			OdinWhite.UpdateColours(DeltaTime);
			Odincharacter.TargetLocation = Odincharacter.vLocation;
			Odincharacter.UpdateAnimation(DeltaTime);
			Odincharacter.UpdateText(DeltaTime);
			if (GlowyBit.fRed == GlowyBit.fTargetRed && GlowyBit.fBlue == GlowyBit.fTargetBlue && GlowyBit.fGreen == GlowyBit.fTargetGreen)
			{
				GetRandomColour.GetRandomBrightColour(ref GlowyBit.fTargetRed, ref GlowyBit.fTargetBlue, ref GlowyBit.fTargetGreen, Game1.Rnd);
				GlowyBit.fColourTransitionTime = Game1.Rnd.Next(10, 200);
				GlowyBit.fColourTransitionTime *= 0.01f;
				GlowyAlphaCycleSpeed = (float)Game1.Rnd.Next(50, 100) * 0.01f;
			}
			GlowyBit.AlphaCycle(GlowyAlphaCycleSpeed, 0.8f, 0.5f);
			GlowyBit.UpdateColours(DeltaTime);
		}
		if (TeleportingAway && OdinWhite.fAlpha == 1f)
		{
			AllowDrawOdin = false;
		}
	}

	public void TeleportAway()
	{
		TeleportingAway = true;
		OdinWhite.SetAlpha(AlphaTargetOnly: true, 0.2f, 0f, 1f);
		odinsbeam.TeleportAway();
	}

	public void DrawOdin(SpriteBatch pointspritebatch)
	{
		if (miniOdin.bActive)
		{
			miniOdin.WorldOffsetDraw(pointspritebatch, AssetContainer.PeopleSheet);
		}
		odinsbeam.DrawOdinsBeam(pointspritebatch);
		if (AllowDrawOdin)
		{
			Odincharacter.DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.PixelFont, Vector2.Zero);
			OdinWhite.WorldOffsetDraw(pointspritebatch, AssetContainer.PeopleSheet);
			GlowyBit.vLocation = Odincharacter.vLocation;
			GlowyBit.DrawOrigin.X = (float)GlowyBit.DrawRect.Width * 0.5f;
			GlowyBit.WorldOffsetDraw(pointspritebatch, AssetContainer.PeopleSheet);
		}
	}
}
