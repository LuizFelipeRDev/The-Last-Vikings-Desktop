namespace TinyNiceVikings.TownMenu.World.FrontTreeLayer;

internal class FireglowAnimation
{
	internal static int FireglowFrame;

	private static float Timer;

	internal static bool GlowFrameSwitch;

	internal static void FireglowAnimator(float DeltaTime)
	{
		GlowFrameSwitch = false;
		Timer -= DeltaTime;
		if (Timer < 0f)
		{
			GlowFrameSwitch = true;
			Timer = Game1.Rnd.Next(20, 50);
			Timer *= 0.01f;
			FireglowFrame++;
			if (FireglowFrame > 1)
			{
				FireglowFrame = 0;
			}
		}
	}
}
