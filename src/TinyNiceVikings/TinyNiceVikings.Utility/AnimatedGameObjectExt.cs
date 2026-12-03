using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.Utility;

public class AnimatedGameObjectExt : GameObject
{
	private Dictionary<string, Animation> animations;

	private float elapsed = 0f;

	private int maxFrame = 0;

	private int currFrame = 0;

	private string currAnimation;

	private float speedMod = 1f;

	private ANIMATION_CALLBACK onCompleteCallbackFunc = null;

	private bool finished = false;

	public int CurrentFrame => currFrame;

	public string CurrentAnimation => currAnimation;

	public AnimatedGameObjectExt()
	{
		animations = new Dictionary<string, Animation>();
		currAnimation = "";
	}

	public void AddAnimation(string name, Rectangle firstRect, int maxFrames, int fps, bool loop = true)
	{
		animations.Add(name, new Animation(name, firstRect, maxFrames, fps, loop));
		if (currAnimation == "")
		{
			currAnimation = name;
			UpdateDrawRect();
		}
	}

	public void AddAnimation(string name, Rectangle firstRect, int[] frames, int fps, bool loop = true)
	{
		animations.Add(name, new Animation(name, firstRect, frames, fps, loop));
		if (currAnimation == "")
		{
			currAnimation = name;
			UpdateDrawRect();
		}
	}

	public void SetAnimationCompleteCallback(ANIMATION_CALLBACK onCompleteCallback)
	{
		onCompleteCallbackFunc = onCompleteCallback;
	}

	public void UpdateAnimatedObject(float DeltaTime)
	{
		elapsed += DeltaTime * speedMod;
		if (elapsed >= animations[currAnimation].frameInterval)
		{
			elapsed -= animations[currAnimation].frameInterval;
			currFrame++;
			if (!finished && currFrame >= animations[currAnimation].maxFrames && onCompleteCallbackFunc != null)
			{
				finished = true;
				onCompleteCallbackFunc(currAnimation);
			}
			if (animations[currAnimation].loop)
			{
				currFrame %= animations[currAnimation].maxFrames;
			}
			if (currFrame >= animations[currAnimation].maxFrames)
			{
				currFrame = animations[currAnimation].maxFrames - 1;
			}
			UpdateDrawRect();
		}
	}

	private void UpdateDrawRect()
	{
		Animation animation = animations[currAnimation];
		Rectangle firstRect = animation.firstRect;
		DrawRect = new Rectangle(firstRect.X + animation.frames[currFrame] * (firstRect.Width + 1), firstRect.Y, firstRect.Width, firstRect.Height);
	}

	public void Play(string name, int startFrame = 0, float _speedMod = 1f)
	{
		speedMod = _speedMod;
		currAnimation = name;
		elapsed = 0f;
		maxFrame = animations[name].maxFrames;
		currFrame = startFrame;
		finished = false;
		UpdateDrawRect();
	}

	public Animation GetAnimation(string name)
	{
		return animations[name];
	}
}
