using LearnGameDev.Sprites;
using Microsoft.Xna.Framework;

namespace LearnGameDev;

public class Projectile : Sprite
{
    private const float _range = 50f;
    
    private float distanceTraveled = 0f;

    public Projectile(Game root) : base(root)
    {
        ObjectWidth = 20.0f;
        MovementSpeed = 10.0f;
    }

    public void HandleInput()
    {
        // if (distanceTraveled >= _range)
        // {
        //     UpdateVisibility("laser",false);
        //     return;
        // }
        
        Location.Y -= MovementSpeed;
        distanceTraveled += MovementSpeed;
    }

    public void Dispose()
    {
       this.Dispose(); 
    }
}