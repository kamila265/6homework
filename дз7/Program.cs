using System;

namespace Lab7_HomeTask
{
    public class Building
    {
        private static uint _lastBuildingNumber = 0;
        private uint _buildingNumber;
        private double _height;
        private int _floors;
        private int _apartments;
        private int _entrances;

        private static uint GenerateBuildingNumber()
        {
            _lastBuildingNumber++;
            return _lastBuildingNumber;
        }

        public Building()
        {
            _buildingNumber = GenerateBuildingNumber();
            _height = 0;
            _floors = 0;
            _apartments = 0;
            _entrances = 0;
        }

        public Building(double height, int floors, int apartments, int entrances)
        {
            _buildingNumber = GenerateBuildingNumber();
            _height = height;
            _floors = floors;
            _apartments = apartments;
            _entrances = entrances;
        }

        public uint BuildingNumber => _buildingNumber;
        public double Height { get => _height; set => _height = value; }
        public int Floors { get => _floors; set => _floors = value; }
        public int Apartments { get => _apartments; set => _apartments = value; }
        public int Entrances { get => _entrances; set => _entrances = value; }

        public double CalculateFloorHeight() => _floors == 0 ? 0 : _height / _floors;
        public double CalculateApartmentsPerEntrance() => _entrances == 0 ? 0 : (double)_apartments / _entrances;
        public double CalculateApartmentsPerFloor() => _floors == 0 ? 0 : (double)_apartments / _floors;

        public void PrintInfo()
        {
            Console.WriteLine($"Здание №{_buildingNumber}: Высота {_height} м, Этажей {_floors}, Квартир {_apartments}, Подъездов {_entrances}");
            Console.WriteLine($"Высота этажа: {CalculateFloorHeight():F2} м, Квартир в подъезде: {CalculateApartmentsPerEntrance():F2}");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Задача: Класс Здание с уникальным номером и методами вычислений.");
            
            Building b1 = new Building(30.5, 10, 120, 4);
            Building b2 = new Building();
            b2.Height = 50;
            b2.Floors = 16;
            b2.Apartments = 240;
            b2.Entrances = 6;
            b1.PrintInfo();
            b2.PrintInfo();
        }
    }
}