using LearnGameDev.Physics;
using LearnGameDev.Sprites;

namespace LearnGameDev.Collisions;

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