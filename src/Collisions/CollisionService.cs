using BoundInTime.Physics;

namespace BoundInTime.Collisions;

public abstract class CollisionService
{
    public static void Calculate(in ICollisionUnit[] collisionUnits)
    {
        foreach (var unit in collisionUnits)
        {
            unit.CollisionHandle();
        }
    }
}