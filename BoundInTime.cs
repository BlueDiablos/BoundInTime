using BoundInTime.Sprites;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace BoundInTime;

public class BoundInTime : Game
{
    private readonly Player _player;
    private readonly Enemy _enemy;
    private SpriteBatch _spriteBatch;
    private UniformGrid.UniformGrid _grid;

    public BoundInTime()
    {
        var graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1600,
            PreferredBackBufferHeight = 900
        };
    
        graphics.ApplyChanges();

        Content.RootDirectory = "Content";

        IsMouseVisible = true;

        _grid = new UniformGrid.UniformGrid(graphics.PreferredBackBufferWidth);
        
        _player = new Player(this, new Vector2(0.0f, 900.0f), _grid);
        _enemy = new Enemy(this, _grid);
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        _player.Update(gameTime, Keyboard.GetState());
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin();
        
        _player.Draw(gameTime, _spriteBatch);
        _enemy.Draw(gameTime, _spriteBatch);
        
        _spriteBatch.End();
        
        base.Draw(gameTime);
    }
}