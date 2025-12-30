using System;
using System.Collections.Generic;
using System.Drawing;

namespace DOTA_CHESS__release_v1._0_
{
    public class Map
    {
        public int width { get; set; }
        public int height { get; set; }
        public Unit[,] cells { get; private set; }
        public List<Unit> allUnits { get; private set; }
        public List<ForestCreep> forestCreeps { get; private set; }
        public List<Point> objects { get; private set; }
        public List<Point> positionCreeps { get; private set; }

        public Map(int width, int height)
        {
            this.width = width;
            this.height = height;
            cells = new Unit[width, height];
            allUnits = new List<Unit>();
            forestCreeps = new List<ForestCreep>();
            objects = new List<Point>();
            positionCreeps = new List<Point>();
        }

        public bool InMap(Point dot) => dot.X >= 0 && dot.X < width && dot.Y >= 0 && dot.Y < height;

        public bool ObjectForPosition(Point position) => objects.Contains(position);

        public bool CellFree(Point dot) => InMap(dot) && cells[dot.X, dot.Y] == null && !ObjectForPosition(dot);

        public bool IsCellFree(Point dot) => CellFree(dot);

        public bool AddUnit(Unit unit, Point dot)
        {
            if (!InMap(dot) || !CellFree(dot)) return false;
            unit.position = dot;
            cells[dot.X, dot.Y] = unit;
            allUnits.Add(unit);
            if (unit is ForestCreep fc) forestCreeps.Add(fc);
            return true;
        }

        public bool RemoveUnit(Unit unit)
        {
            if (unit == null || !InMap(unit.position)) return false;
            if (cells[unit.position.X, unit.position.Y] != unit) return false;
            cells[unit.position.X, unit.position.Y] = null;
            allUnits.Remove(unit);
            if (unit is ForestCreep fc) forestCreeps.Remove(fc);
            return true;
        }

        public bool MoveUnit(Unit unit, Point newPosition)
        {
            if (unit == null || !unit.alive) return false;
            if (!InMap(newPosition) || !CellFree(newPosition)) return false;
            cells[unit.position.X, unit.position.Y] = null;
            unit.position = newPosition;
            cells[newPosition.X, newPosition.Y] = unit;
            return true;
        }

        public Unit TakeUnitForPosition(Point position)
        {
            if (!InMap(position)) return null;
            return cells[position.X, position.Y];
        }

        public List<Unit> TakeUnitInRadius(Point mid, int radius)
        {
            var unitsInRadius = new List<Unit>();
            foreach (var unit in allUnits)
            {
                if (!unit.alive) continue;
                double distance = Math.Sqrt(Math.Pow(unit.position.X - mid.X, 2) + Math.Pow(unit.position.Y - mid.Y, 2));
                if (distance <= radius) unitsInRadius.Add(unit);
            }
            return unitsInRadius;
        }

        public void AddObject(Point dot)
        {
            if (!objects.Contains(dot) && InMap(dot)) objects.Add(dot);
        }

        public void AddPositionCreep(Point dot)
        {
            if (!positionCreeps.Contains(dot) && InMap(dot)) positionCreeps.Add(dot);
        }

        public void DeletePositionCreep(Point dot) => positionCreeps.Remove(dot);

        public void DeleteObject(Point dot) => objects.Remove(dot);
    }
}
