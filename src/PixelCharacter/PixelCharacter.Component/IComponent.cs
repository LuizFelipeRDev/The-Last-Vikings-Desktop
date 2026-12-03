using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace PixelCharacter.Component;

public abstract class IComponent
{
	public virtual void Initialise(object param)
	{
	}

	public virtual void Update(float DeltaTime, Character character)
	{
	}

	public virtual void Draw(SpriteBatch pointspritebatch, Texture2D SpriteSheet)
	{
	}

	public virtual void Draw(SpriteBatch pointspritebatch, Texture2D SpriteSheet, SpriteFont GameFont)
	{
	}

	public virtual void Draw(SpriteBatch pointspritebatch, Texture2D SpriteSheet, SpriteFont GameFont, Vector2 characterLocationInScreenSpace, Vector2 characterLocationInWorldSpace)
	{
	}

	public virtual void Draw(SpriteBatch pointspritebatch, Texture2D SpriteSheet, SpringFont GameFont)
	{
	}

	public virtual void Draw(SpriteBatch pointspritebatch, Texture2D SpriteSheet, SpringFont GameFont, Vector2 characterLocationInScreenSpace, Vector2 characterLocationInWorldSpace)
	{
	}

	public virtual void DrawComponentWithInternalTexture(SpriteBatch pointspritebatch)
	{
	}

	public virtual void DrawComponentWithInternalTexture(SpriteBatch poinspritebatch, Vector2 characterLocationInScreenSpace, Vector2 characterLocationInWorldSpace)
	{
	}

	public virtual void DrawComponentWithInternalTexture(SpriteBatch pointspritebatch, SpriteFont GameFont)
	{
	}

	public virtual void DrawComponentWithInternalTexture(SpriteBatch poinspritebatch, SpriteFont GameFont, Vector2 characterLocationInScreenSpace, Vector2 characterLocationInWorldSpace)
	{
	}

	public virtual void DrawComponentWithInternalTexture(SpriteBatch pointspritebatch, SpringFont GameFont)
	{
	}

	public virtual void DrawComponentWithInternalTexture(SpriteBatch poinspritebatch, SpringFont GameFont, Vector2 characterLocationInScreenSpace, Vector2 characterLocationInWorldSpace)
	{
	}

	public virtual void Save(Writer saveWriter)
	{
	}

	public virtual void Load(Reader saveReader)
	{
	}
}
