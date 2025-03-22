using System;
using LearnGameDev.Collisions;
using LearnGameDev.Physics;
using Microsoft.Xna.Framework;

namespace LearnGameDev.UniformGrid;

public class UniformGrid
{
    private int CellsCountX;
    
    private int CellsCountY;

    private const int CellsSize = 80;

    private ICollisionUnit[,] _cells;

    public UniformGrid(int screenWidth, int screenHeight)
    {
        CellsCountX = screenWidth / CellsSize;
        CellsCountY = screenHeight / CellsSize;
        
        _cells = new ICollisionUnit[CellsCountX, CellsCountY];
    }

    private void ClearGrid()
    {
        for (var x = 0; x < CellsCountX; x++)
        {
            for (var y = 0; y < CellsCountY; y++)
            {
                _cells[x, y] = null;
            }
        }
    }

    public void Add(in ICollisionUnit unit)
    {
        var cellX = unit.CalculateAABB().X / CellsSize;
        var cellY = unit.CalculateAABB().Y / CellsSize;

        unit.PreviousUnit = null;
        _cells[cellX, cellY] = unit;

        if (unit.NextUnit != null)
        {
            unit.NextUnit.PreviousUnit = unit;
        }

        unit.CellLocation = new Vector2(cellX, cellY);
    }

    public void HandleCollisions()
    {
        for (var x = 0; x < CellsCountX; x++)
        {
            for (var y = 0; y < CellsCountY; y++)
            {
                CellHandler(_cells[x, y]);
            }
        }
    }

    public void Move(in ICollisionUnit collisionUnit)
    {
        var currentCellX = (int)(collisionUnit.CellLocation.X);
        Console.WriteLine($"Old cell X: {collisionUnit.CellLocation.X}");

        var currentCellY = (int)(collisionUnit.CellLocation.Y);
        Console.WriteLine($"Old cell Y: {collisionUnit.CellLocation.Y}");

        var newCellX = (int)collisionUnit.CalculateAABB().Location.X / CellsSize;
        Console.WriteLine($"Cell X: {newCellX}");

        var newCellY = (int)collisionUnit.CalculateAABB().Location.Y / CellsSize;
        Console.WriteLine($"Cell Y: {newCellY}");

        if (currentCellX == newCellX && currentCellY == newCellY) return;

        if (collisionUnit.PreviousUnit != null)
        {
            //unlink the unit
            collisionUnit.PreviousUnit.NextUnit = collisionUnit.NextUnit;
        }

        if (collisionUnit.NextUnit != null)
        {
            collisionUnit.NextUnit.PreviousUnit = collisionUnit.PreviousUnit;
        }

        if (_cells[currentCellX, currentCellY] == collisionUnit)
        {
            //remove the unit if its the head
            _cells[currentCellX, currentCellY] = collisionUnit.NextUnit;
        }

        Add(collisionUnit);
    }

    private void CellHandler(ICollisionUnit unit)
    {
        while (unit != null)
        {
            var otherUnit = unit.NextUnit;
            while (otherUnit != null)
            {
                if (unit.CalculateAABB().Intersects(otherUnit.CalculateAABB()))
                {
                    CollisionService.Calculate([unit, otherUnit]);
                }

                otherUnit = otherUnit.NextUnit;
            }

            unit = unit.NextUnit;
        }
    }
}