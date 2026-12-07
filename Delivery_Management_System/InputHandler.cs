using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal static class InputHandler
    {

        static int GetInt(string InputNeed)
        {
            while (true)
            {
                Console.Write($"{InputNeed} : ");
                if (!int.TryParse(Console.ReadLine(), out int res))
                     Console.WriteLine("Invalid value , please try again");
                else
                    return res;
            }
        }
        static decimal GetDecimal(string InputNeed)
        {
            while (true)
            {
                Console.Write($"{InputNeed} : ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal res))
                    Console.WriteLine("Invalid value , please try again");
                else
                    return res;
            }
        }

        static double GetDouble(string InputNeed)
        {
            while (true)
            {
                Console.Write($"{InputNeed} : ");
                if (!double.TryParse(Console.ReadLine(), out double res))
                    Console.WriteLine("Invalid value , please try again");
                else
                    return res;
            }
        }
        public static Shipment GetShipmentFromUser()
        {
            Console.Write("Traking code : ");
            string TrackingCode = Console.ReadLine()!;

            Console.Write("Description : ");
            string Description = Console.ReadLine()!;

            double Weight = GetDouble("Weight");
            decimal Fee = GetDecimal("Fee");

            Console.Write("City : ");
            string City = Console.ReadLine()!;

            Console.Write("Street : ");
            string Street = Console.ReadLine()!;

            int BuldingNumber = GetInt("BuldingNumber");
            

            DeliveryAddress DelivaryAddressObj = new DeliveryAddress(City, Street, BuldingNumber);
            Shipment ShipmentObj = new Shipment(TrackingCode, Description, Weight, Fee, DelivaryAddressObj);

            return ShipmentObj;

        }
    }
}
