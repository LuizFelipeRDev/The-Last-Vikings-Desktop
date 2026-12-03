using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.WeaponMergeReveal.ForgeData;

namespace TinyNiceVikings.WeaponMergeReveal.ForgeEnvironment;

internal class vSpikesAndPlatform
{
	private GameObject Spikes;

	private GameObject Platform;

	internal static int Frame;

	private float Timer;

	private Rectangle SpikeBaseRect;

	private Rectangle PlatformBaseRect;

	public vSpikesAndPlatform()
	{
		Frame = 0;
		Spikes = new GameObject();
		Spikes.DrawRect = TinyNiceVikings.WeaponMergeReveal.ForgeData.ForgeData.GetSpikesFrontRectangle();
		SpikeBaseRect = Spikes.DrawRect;
		Spikes.scale = SceneData.PixelScale;
		Spikes.SetDrawOriginToCentre();
		Spikes.DrawOrigin.Y = Spikes.DrawRect.Height;
		Platform = new GameObject();
		Platform.DrawRect = TinyNiceVikings.WeaponMergeReveal.ForgeData.ForgeData.GetPlatformRectangle();
		PlatformBaseRect = Platform.DrawRect;
		Platform.scale = SceneData.PixelScale;
		Platform.SetDrawOriginToCentre();
		Platform.DrawOrigin.Y = Platform.DrawRect.Height;
		Spikes.vLocation = new Vector2(0f, 0f);
		Platform.vLocation = new Vector2(-5f, 0f);
	}

	public void UpdateVSpikesAndPlatform(float DeltaTime)
	{
		Timer -= DeltaTime;
		if (Timer < 0f)
		{
			Timer = Game1.Rnd.Next(20, 40);
			Timer *= 0.01f;
			if (Frame > 1)
			{
				Frame = 0;
			}
			if (Frame == 0)
			{
				Spikes.DrawRect = SpikeBaseRect;
				Platform.DrawRect = PlatformBaseRect;
			}
			else
			{
				Spikes.DrawRect.Y = 615;
				Platform.DrawRect.X = 356;
			}
			Frame++;
		}
	}

	public void DrawVSpikesAndPlatform(SpriteBatch pointspritebatch)
	{
		Spikes.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, Spikes.vLocation, Spikes.scale, 0f);
		Platform.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, Platform.vLocation, Platform.scale, 0f);
	}
}
