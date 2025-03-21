using LearnGameDev.Physics;

namespace LearnGameDev.Collisions;

public class CollisionService
{
    private ICollisionUnit player;

    private ICollisionUnit gameObject;

    public CollisionService(ICollisionUnit player, ICollisionUnit gameObject)
    {
        this.player = player;
        this.gameObject = gameObject;
    }

    public void Calculate()
    {

    }
}