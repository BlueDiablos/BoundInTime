using System;
using BoundInTime.Collisions;
using BoundInTime.Physics;
using Microsoft.Xna.Framework;

namespace BoundInTime.UniformGrid;

public class UniformGrid
{
    private int CellsCount;

    private const int CellsSize = 80;

    private ICollisionUnit[,] _cells;

    public UniformGrid(int width)
    {
        CellsCount = width / CellsSize;
       _cells = new ICollisionUnit[CellsCount, CellsCount]; 
    }

    public void Add(in ICollisionUnit unit)
    {
        var cellX = unit.CalculateAABB().X / CellsSize;
        var cellY = unit.CalculateAABB().Y / CellsSize;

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

        var currentCellY = (int)(collisionUnit.CellLocation.Y);

        var newCellX = (int)collisionUnit.CalculateAABB().Location.X / CellsSize;

        var newCellY = (int)collisionUnit.CalculateAABB().Location.Y / CellsSize;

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

    /// <summary>
    /// Confirms if the object is touching the edge of the map and should not be able to move beyond this point
    /// </summary>
    /// <param name="unit"></param>
    /// <returns>true/false</returns>
    public bool IsOutOfBound(in ICollisionUnit unit)
    {
        var cellX = unit.CalculateAABB().X / CellsSize;
        var cellY = unit.CalculateAABB().Y / CellsSize;
        
        //todo - this is only a test but should be developed further by checking if the location
        //cell its at is colliding with the next scene 
        return cellX < 0 || cellX >= CellsCount || cellY < 0 || cellY >= CellsCount;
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
                    Console.WriteLine("Collision!");
                    CollisionService.Calculate([unit, otherUnit]);
                }

                otherUnit = otherUnit.NextUnit;
            }

            unit = unit.NextUnit;
        }
    }

}