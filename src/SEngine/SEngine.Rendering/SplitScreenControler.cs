using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Rendering;

public class SplitScreenControler
{
	public static List<Viewport> viewports;

	public static void ReInitializeSplitScreen(GraphicsDeviceManager graphicsdevice, Vector2 screenResolution)
	{
		graphicsdevice.PreferredBackBufferWidth = (int)screenResolution.X;
		graphicsdevice.PreferredBackBufferHeight = (int)screenResolution.Y;
		Viewport viewport;
		if (Flags.Platform_DualScreen)
		{
			if (Flags.PlatformIsWiiU)
			{
				viewport = viewports[0];
				viewport.X = 0;
				viewport.Y = 0;
				viewport.Width = (int)screenResolution.X;
				viewport.Height = 540;
				viewport = viewports[1];
				viewport.X = 159;
				viewport.Y = 540;
				viewport.Width = 640;
				viewport.Height = 360;
			}
			else if (Flags.PlatformIs3DS)
			{
				viewport = viewports[0];
				viewport.X = 0;
				viewport.Y = 0;
				viewport.Width = 400 * Flags.WindowsScreenResZoom_For3DS;
				viewport.Height = 240 * Flags.WindowsScreenResZoom_For3DS;
				viewport = viewports[1];
				viewport.X = 40 * Flags.WindowsScreenResZoom_For3DS;
				viewport.Y = 240 * Flags.WindowsScreenResZoom_For3DS;
				viewport.Width = 320 * Flags.WindowsScreenResZoom_For3DS;
				viewport.Height = 240 * Flags.WindowsScreenResZoom_For3DS;
			}
			else
			{
				if (!Flags.PlatformIsHalf_NativeSplitScreen)
				{
					throw new Exception("DAMN YOU DONT KNWOW AHT PLATFORM THIS IS!");
				}
				viewport = viewports[0];
				viewport.X = 0;
				viewport.Y = 0;
				viewport.Width = (int)screenResolution.X;
				viewport.Height = (int)screenResolution.Y / 2;
				viewport = viewports[1];
				viewport.X = 0;
				viewport.Y = (int)screenResolution.Y / 2;
				viewport.Width = (int)screenResolution.X;
				viewport.Height = (int)screenResolution.Y - (int)screenResolution.Y / 2;
			}
		}
		else
		{
			viewport = viewports[0];
			viewport.Width = (int)screenResolution.X;
			viewport.Height = (int)screenResolution.Y;
		}
		viewports[0] = viewport;
	}

	public static void InitializeSplitScreen(GraphicsDeviceManager graphicsdevice)
	{
		viewports = new List<Viewport>();
		Viewport item = default(Viewport);
		if (Flags.Platform_DualScreen)
		{
			if (Flags.PlatformIsWiiU)
			{
				item.X = 0;
				item.Y = 0;
				item.Width = graphicsdevice.PreferredBackBufferWidth;
				item.Height = 540;
				viewports.Add(item);
				item.X = 159;
				item.Y = 540;
				item.Width = 640;
				item.Height = 360;
				viewports.Add(item);
				return;
			}
			if (Flags.PlatformIs3DS)
			{
				item.X = 0;
				item.Y = 0;
				item.Width = 400 * Flags.WindowsScreenResZoom_For3DS;
				item.Height = 240 * Flags.WindowsScreenResZoom_For3DS;
				viewports.Add(item);
				item = new Viewport
				{
					X = 40 * Flags.WindowsScreenResZoom_For3DS,
					Y = 240 * Flags.WindowsScreenResZoom_For3DS,
					Width = 320 * Flags.WindowsScreenResZoom_For3DS,
					Height = 240 * Flags.WindowsScreenResZoom_For3DS
				};
				viewports.Add(item);
				return;
			}
			if (!Flags.PlatformIsHalf_NativeSplitScreen)
			{
				throw new Exception("DAMN YOU DONT KNWOW AHT PLATFORM THIS IS!");
			}
			item.X = 0;
			item.Y = 0;
			item.Width = graphicsdevice.PreferredBackBufferWidth;
			item.Height = graphicsdevice.PreferredBackBufferHeight / 2;
			viewports.Add(item);
			item = new Viewport
			{
				X = 0,
				Y = graphicsdevice.PreferredBackBufferHeight / 2,
				Width = graphicsdevice.PreferredBackBufferWidth,
				Height = graphicsdevice.PreferredBackBufferHeight - graphicsdevice.PreferredBackBufferHeight / 2
			};
			viewports.Add(item);
		}
		else
		{
			item.Width = graphicsdevice.PreferredBackBufferWidth;
			item.Height = graphicsdevice.PreferredBackBufferHeight;
			viewports.Add(item);
		}
	}
}
