using System;
using BoundInTime.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace BoundInTime.Sprites;

public class Player : Sprite, ICollisionUnit
{
    private bool _isJumping;

    private bool _isFalling;

    private const float JumpHeight = 100.0f;

    private const float JumpVelocity = 8.0f;

    public Vector2 CellLocation { get; set; }

    public ICollisionUnit NextUnit { get; set; }

    public ICollisionUnit PreviousUnit { get; set; }
    
    private UniformGrid.UniformGrid _grid;

    public Player(Game root, Vector2 location, in UniformGrid.UniformGrid grid) : base(root)
    {
        ObjectWidth = 128.0f;
        Texture = root.Content.Load<Texture2D>("laser");
        SourceRectangle = new Rectangle(0, 0, Texture.Width, Texture.Height);
        Origin = new Vector2(Texture.Width / 2, Texture.Height);
        MovementSpeed = 4.0f;
        location.Y = GetFloor();
        Location = location;
        _grid = grid;
        _grid.Add(this);
    }

    private bool IsTouchingGround()
    {
        return Location.Y >= GetFloor();
    }

    private void HandleInput(KeyboardState currentKeyboardState)
    {
        if (_grid.IsOutOfBound(this))
        {
            return;
        }
        
        if (currentKeyboardState.IsKeyDown(Keys.A))
        {
            if (Location.X - MovementSpeed != 0)
            {
                Location.X -= MovementSpeed;
                Angle = -0.11f;
            }
        }

        if (currentKeyboardState.IsKeyDown(Keys.D))
        {
            if (Math.Abs(Location.X + MovementSpeed - 1600.0f) > 0.1)
            {
                Location.X += MovementSpeed;
                Angle = 0.11f;
            }
        }

        if (currentKeyboardState.IsKeyDown(Keys.S))
        {
            if (!IsTouchingGround())
            {
                Location.Y += MovementSpeed;
            }
        }

        if (currentKeyboardState.IsKeyDown(Keys.W))
        {
        }

        if (currentKeyboardState.IsKeyDown(Keys.Space))
        {
            if (IsTouchingGround())
            {
                _isJumping = true;
            }
        }

        if (_isJumping)
        {
            if (Location.Y - JumpVelocity <= GetFloor() - JumpHeight)
            {
                _isJumping = false;
                _isFalling = true;
                ReturnToFloor();
                return;
            }

            Location.Y -= JumpVelocity;
        }

        if (_isFalling)
        {
            if (IsTouchingGround())
            {
                _isFalling = false;
            }

            ReturnToFloor();
        }
    }

    private void ReturnToFloor()
    {
        if (IsTouchingGround())
        {
            _isFalling = false;
        }

        Location.Y += JumpVelocity;
    }

    public void Update(GameTime gameTime, KeyboardState currentKeyboardState)
    {
        HandleInput(currentKeyboardState);
        _grid.Move(this);
        _grid.HandleCollisions();
    }

    public Rectangle CalculateAABB()
    {
        return new Rectangle((int)Location.X, (int)Location.Y, (int)Texture.Width, (int)Texture.Height);
    }

    public void CollisionHandle()
    {
        this.Location = new Vector2(0.0f,900.0f);
    }

    public bool InAnimate()
    {
        return false;
    }
}