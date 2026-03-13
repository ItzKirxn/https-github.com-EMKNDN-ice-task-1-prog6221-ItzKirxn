using System;

namespace PropertyTaxSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            House house1 = new House();

            house1.Rooms = 3;
            house1.Bathrooms = 2;
            house1.MarketValue = 850000m;
            house1.PropertyReduction = 15000m;
            house1.MunicipalRate = 0.05m;

            house1.PrintDetails();

            Console.ReadLine();
        }
    }
}