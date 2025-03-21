using LearnGameDev.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LearnGameDev.Sprites;

public class Enemy : Sprite, ICollisionUnit
{
    public UniformGrid.UniformGrid Grid { get; }

    public Vector2 CellLocation { get; set; }

    public ICollisionUnit NextUnit { get; set; }

    public ICollisionUnit PreviousUnit { get; set; }

    public Rectangle CalculateAABB()
    {
        return new Rectangle((int)Location.X, (int)Location.Y, (int)Texture.Width, (int)Texture.Height);
    }

    public Enemy(Game root, in UniformGrid.UniformGrid grid) : base(root)
    {
        ObjectWidth = 128.0f;
        Texture = root.Content.Load<Texture2D>("laser");
        SourceRectangle = new Rectangle(0, 0, Texture.Width, Texture.Height);
        Origin = new Vector2(Texture.Width / 2, Texture.Height);
        Location.Y = GetFloor();
        Location.X += 40;
        base.Location = Location;
        Grid = grid;
        grid.Add(this);
    }

    public void Destroy()
    {
        throw new System.NotImplementedException();
    }
}