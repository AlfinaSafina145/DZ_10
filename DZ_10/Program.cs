using System;
using DZ_10.Classes;
using DZ_10.Model;

namespace BuildingApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Создаем первое здание:");
            Building house1 = Creator.CreateBuild(30.0, 10, 120, 2);
            house1.PrintInfo();

            Console.WriteLine("\nСоздаем второе здание (перегрузка с параметрами):");
            Building house2 = Creator.CreateBuild(15.5, 5, 40, 1);
            house2.PrintInfo();

            Console.WriteLine("\nСоздаем третье здание (перегрузка без параметров):");
            Building house3 = Creator.CreateBuild();
            house3.PrintInfo();

            Console.WriteLine("\nВсе здания в фабрике:");
            foreach (Building b in Creator.GetAllBuilds())
                Console.WriteLine($"Здание №{b.BuildingNumber}: {b.Floors} этажей, {b.ApartmentsTotal} квартир");

            int numberToRemove = house2.BuildingNumber;
            Console.WriteLine($"\nУдаляем здание №{numberToRemove}: {Creator.RemoveBuild(numberToRemove)}");

            Building found = Creator.GetBuild(numberToRemove);
            if (found == null)
                Console.WriteLine($"Попытка получить здание №{numberToRemove}: не найдено");
            else
                Console.WriteLine($"Попытка получить здание №{numberToRemove}: найдено здание №{found.BuildingNumber}");
        }
    }
}