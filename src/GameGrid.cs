using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace LearnGameDev;

public class GameGrid : IGameComponent
{
    private Dictionary<Guid, Vector2> ObjectPositions { get; } = new();

    public void UpdateObjectPosition(Guid objectId, Vector2 position)
    {
        ObjectPositions[objectId] = position;
    }

    public void GetObjectPosition(Guid objectId, out Vector2 position)
    {
        position = ObjectPositions[objectId];
    }

    public void AddObject(Guid objectId, Vector2 position)
    {
        ObjectPositions.Add(objectId, position);
    }

    public void DeleteObject(Guid objectId)
    {
        ObjectPositions.Remove(objectId);
    }

    public Guid Collision(Vector2 position, Guid guid)
    {
        foreach (var gameObjects in ObjectPositions)
        {
            if (gameObjects.Key == guid)
            {
                continue;
            }
            
            // if (gameObjects.Value.X == position.X)
            // {
            //     return gameObjects.Key;
            // }
        }       
        
        return Guid.Empty;
    }
    
    public void Initialize()
    {
        
    }
}