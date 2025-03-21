using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LearnGameDev.Sprites;

public abstract class Sprite(Game root)
{
    public Guid Id { get; } = Guid.NewGuid();

    protected float MovementSpeed { get; set; }

    protected Vector2 Location;

    protected Vector2 Origin;

    protected Texture2D Texture;

    protected float Angle { get; set; }

    protected float ObjectWidth;

    protected Rectangle SourceRectangle { get; set; }

    protected float GetFloor()
    {
        return root.GraphicsDevice.Viewport.Height - ObjectHeight;
    }

    protected float ObjectHeight
    {
        get
        {
            var scale = ObjectWidth / Texture.Width;
            return Texture.Height * scale;
        }
    }

    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Texture, Location, SourceRectangle, Color.White, Angle, Origin, 1.0f, SpriteEffects.None,
            0.0f);
    }
}