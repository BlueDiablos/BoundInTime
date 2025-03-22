using Microsoft.Xna.Framework;

namespace BoundInTime.Physics;

public interface ICollisionUnit
{
    Vector2 CellLocation { get; set; }
    
    ICollisionUnit NextUnit { get; set; }
    
    ICollisionUnit PreviousUnit { get; set; }

    Rectangle CalculateAABB();

    void CollisionHandle();

    bool InAnimate();
}