using System;

namespace PropertyTaxSystem
{
    class House
    {
        private int rooms;
        private int bathrooms;
        private decimal marketValue;
        private decimal propertyReduction;
        private decimal municipalRate;

        public int Rooms
        {
            get { return rooms; }
            set
            {
                if (value <= 0)
                    Console.WriteLine("Rooms must be greater than 0");
                else
                    rooms = value;
            }
        }

        public int Bathrooms
        {
            get { return bathrooms; }
            set
            {
                if (value <= 0)
                    Console.WriteLine("Bathrooms must be greater than 0");
                else
                    bathrooms = value;
            }
        }

        public decimal MarketValue
        {
            get { return marketValue; }
            set
            {
                if (value <= 0)
                    Console.WriteLine("Market value must be greater than 0");
                else
                    marketValue = value;
            }
        }

        public decimal PropertyReduction
        {
            get { return propertyReduction; }
            set
            {
                if (value < 0)
                    Console.WriteLine("Property reduction cannot be negative");
                else
                    propertyReduction = value;
            }
        }

        public decimal MunicipalRate
        {
            get { return municipalRate; }
            set
            {
                if (value < 0.01m || value > 0.10m)
                    Console.WriteLine("Municipal rate must be between 0.01 and 0.10");
                else
                    municipalRate = value;
            }
        }

        public decimal CalculateAdjustedValue()
        {
            return MarketValue - PropertyReduction;
        }

        public decimal CalculateAnnualTax()
        {
            return CalculateAdjustedValue() * MunicipalRate;
        }

        public decimal CalculateMonthlyTax()
        {
            return CalculateAnnualTax() / 12;
        }

        public void PrintDetails()
        {
            Console.WriteLine("------ PROPERTY DETAILS ------");
            Console.WriteLine("Rooms: " + Rooms);
            Console.WriteLine("Bathrooms: " + Bathrooms);
            Console.WriteLine("Market Value: R" + MarketValue);
            Console.WriteLine("Property Reduction: R" + PropertyReduction);
            Console.WriteLine("Municipal Rate: " + MunicipalRate);

            Console.WriteLine("\n------ TAX CALCULATIONS ------");
            Console.WriteLine("Adjusted Value: R" + CalculateAdjustedValue());
            Console.WriteLine("Annual Tax Amount: R" + CalculateAnnualTax());
            Console.WriteLine("Monthly Tax Amount: R" + CalculateMonthlyTax());
        }
    }
}