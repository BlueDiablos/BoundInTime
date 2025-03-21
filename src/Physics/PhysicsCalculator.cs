using System.Numerics;

namespace LearnGameDev.Physics;

public class PhysicsCalculator
{
    private float DirectionalForce;

    private Vector2 Direction;

    private const float DirectionalForceMax = 10f;

    private float WalkingForce;
    
    private const float WalkingForceMax = 0.5f;

    private float GravityForce;
    
    private const float GravityForceMax = 25f;

    private float JumpForce;
    
    private const float JumpForceMax = 5f;

    private int InAirFrames;

    private const int InAirFramesMax = 90;
}