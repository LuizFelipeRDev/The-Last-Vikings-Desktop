using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Utility;

public class Animation
{
	public string name;

	public Rectangle firstRect;

	public int maxFrames;

	public int[] frames;

	public float frameInterval;

	public bool loop;

	public Animation(string _name, Rectangle _firstRect, int _maxFrames, int _fps, bool _loop)
	{
		name = _name;
		firstRect = _firstRect;
		maxFrames = _maxFrames;
		frames = new int[_maxFrames];
		for (int i = 0; i < _maxFrames; i++)
		{
			frames[i] = i;
		}
		frameInterval = 1f / (float)_fps;
		loop = _loop;
	}

	public Animation(string _name, Rectangle _firstRect, int[] _frames, int _fps, bool _loop)
	{
		name = _name;
		firstRect = _firstRect;
		maxFrames = _frames.Length;
		frameInterval = 1f / (float)_fps;
		loop = _loop;
		frames = _frames;
	}
}
