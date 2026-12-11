using DZ_10.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DZ_10.Classes
{
    public class Creator
    {
        // Хеш-таблица
        private static readonly Dictionary<int, Building> buildings = new Dictionary<int, Building>();

        private Creator() { }

        public static Building CreateBuild(double height, int floors, int apartmentsTotal, int entrances)
        {
            Building b = new Building(height, floors, apartmentsTotal, entrances);
            buildings.Add(b.BuildingNumber, b);
            return b;
        }

        public static Building CreateBuild()
        {
            return CreateBuild(height: 20.0, floors: 5, apartmentsTotal: 60, entrances: 2);
        }

        // Получаем здание по номеру
        public static Building GetBuild(int buildingNumber)
        {
            if (buildings.TryGetValue(buildingNumber, out Building b))
                return b;
            return null;
        }

        public static bool RemoveBuild(int buildingNumber)
        {
            return buildings.Remove(buildingNumber);
        }

        public static IEnumerable<Building> GetAllBuilds()
        {
            return buildings.Values;
        }
    }
}
