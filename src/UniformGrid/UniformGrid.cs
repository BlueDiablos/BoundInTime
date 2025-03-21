using System;
using LearnGameDev.Physics;
using Microsoft.Xna.Framework;

namespace LearnGameDev.UniformGrid;

public class UniformGrid
{
    private const int CellsCount = 10;

    private const int CellsSize = 80;

    private ICollisionUnit[,] _cells = new ICollisionUnit[CellsCount, CellsCount];

    public UniformGrid()
    {
        ClearGrid();
    }

    private void ClearGrid()
    {
        for (var x = 0; x < CellsCount; x++)
        {
            for (var y = 0; y < CellsCount; y++)
            {
                _cells[x, y] = null;
            }
        }
    }

    public void Add(in ICollisionUnit unit)
    {
        var cellX = unit.CalculateAABB().X / CellsSize;
        var cellY = unit.CalculateAABB().Y  / CellsSize;

        unit.PreviousUnit = null;
        unit.NextUnit = _cells[cellX, cellY];
        _cells[cellX, cellY] = unit;

        if (unit.NextUnit != null)
        {
            unit.NextUnit.PreviousUnit = unit;
        }

        unit.CellLocation = new Vector2(cellX, cellY);
    }

    public void HandleCollisions()
    {
        for (var x = 0; x < CellsCount; x++)
        {
            for (var y = 0; y < CellsCount; y++)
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
            Console.WriteLine("Unlinking unit");
            //unlink the unit
            collisionUnit.PreviousUnit.NextUnit = collisionUnit.NextUnit;
        }

        if (collisionUnit.NextUnit != null)
        {
            Console.WriteLine("Setting nexts previous to current previous");
            collisionUnit.NextUnit.PreviousUnit = collisionUnit.PreviousUnit;
        }

        //todo handle out of bounds
        if (_cells[currentCellX, currentCellY] == collisionUnit)
        {
            //remove the unit if its the head
            Console.WriteLine("removing the unit since its head");
            _cells[currentCellX, currentCellY] = collisionUnit.NextUnit;
        }

        Add(collisionUnit);
    }

    private static void CellHandler(ICollisionUnit unit)
    {
        while (unit != null)
        {
            var otherUnit = unit.NextUnit;
            while (otherUnit != null)
            {
                if (unit.CalculateAABB().Intersects(otherUnit.CalculateAABB()))
                {
                    //todo handle collision 
                }

                otherUnit = otherUnit.NextUnit;
            }

            unit = unit.NextUnit;
        }
    }
}