using Microsoft.Xna.Framework;

namespace LearnGameDev.Physics;

public interface ICollisionUnit
{
    Vector2 CellLocation { get; set; }
    
    ICollisionUnit NextUnit { get; set; }
    
    ICollisionUnit PreviousUnit { get; set; }

    Rectangle CalculateAABB();

    void CollisionHandle();
}