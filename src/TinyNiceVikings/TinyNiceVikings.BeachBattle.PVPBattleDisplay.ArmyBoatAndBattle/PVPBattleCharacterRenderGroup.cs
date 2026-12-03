using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;

internal class PVPBattleCharacterRenderGroup
{
	public Character characterRef;

	private GameObject splat;

	private bool disabled = false;

	public Texture2D TextureToDrawHeroWith;

	private Rectangle[] SPLATRECTS = new Rectangle[4]
	{
		new Rectangle(3, 636, 16, 23),
		new Rectangle(17, 636, 16, 23),
		new Rectangle(34, 638, 15, 21),
		new Rectangle(51, 637, 17, 22)
	};

	public PVPBattleCharacterRenderGroup(Character _character, Texture2D _TextureToDrawWith)
	{
		TextureToDrawHeroWith = _TextureToDrawWith;
		characterRef = _character;
		splat = new GameObject();
		splat.bActive = false;
		splat.scale = SceneData.PixelScale;
	}

	public void Disable()
	{
		disabled = true;
		characterRef.bActive = false;
	}

	public void PlaySplat()
	{
		if (!disabled)
		{
			splat.bActive = true;
			splat.SetAlpha(AlphaTargetOnly: false, 0.4f, 0.9f, 0f);
			splat.DrawRect = SPLATRECTS[Game1.Rnd.Next(SPLATRECTS.Length)];
			splat.DrawOrigin.X = (float)splat.DrawRect.Width * 0.5f;
			splat.DrawOrigin.Y = splat.DrawRect.Height;
			splat.vLocation = characterRef.vLocation;
		}
	}

	public void UpdateCharacterRenderGroup(float DeltaTime)
	{
		if (!splat.bActive && !characterRef.bActive)
		{
			PlaySplat();
		}
		if (splat.bActive)
		{
			splat.UpdateColours(DeltaTime);
		}
		characterRef.UpdateColours(DeltaTime);
	}

	public void DrawCharacterRenderGroup(SpriteBatch pointspritebatch)
	{
		if (splat.bActive)
		{
			splat.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheet);
		}
		if (!splat.bActive)
		{
			characterRef.DrawCharacter(pointspritebatch, TextureToDrawHeroWith, Vector2.Zero, _isDrawingBaseObject: true, _isUsingScreenReductionMultiplier: false);
		}
	}
}
