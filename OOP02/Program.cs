using OOP02.Classes;
using OOP02.Structs;

namespace OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part 01 : Theoretical Questions
            #region Question 1

            /*a. 
            *  1- Class is a reference type and struct is a value type
            *  2- Class is allocated on the heap and struct is allocated on the stack
            *  3- Class Copies the reference and struct copies the value
            *  4- Class supports inheritance and struct does not support inheritance
            *  5- Class can have a default constructor and struct cannot have a default constructor
            *  6- Class can be null and struct cannot be null
            *  7- Class is best for complex data types and struct is best for simple data types
            *  
            * b. Classes Share state via references, support inheritance/polymorphism
            *  manage complex lifecycles and resources and avoid large data copies
           */

            #endregion

            #region Question 2

            /*
             * a) Shipment is the parent class
             * b)ExpressShipment is the child class
             * c)TrackingCode is inherited by ExpressShipment
             * 
             * d)Inheritance is better than duplicating code across multiple classes because
             * it centralizes shared behavior in a single place, reduces maintenance errors
             * 
             * 
             * 
             * 
             * 
             * 
             */


            #endregion

            #endregion

            #region Part 02 : Practical

            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();
            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("\n--- Enter Standard Shipment Details ---");
            StandardShipment standardShipment = ReadStandardShipmentFromUser();

            Console.WriteLine("\n--- Enter Express Shipment Details ---");
            ExpressShipment expressShipment = ReadExpressShipmentFromUser();

            Console.WriteLine("\n--- Enter International Shipment Details ---");
            InternationalShipment internationalShipment = ReadInternationalShipmentFromUser();

            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            Console.WriteLine();
            center.PrintAllShipments();

            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine();
            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine($"\nNo shipment found with tracking code '{searchCode}'.");
            }

            Console.Write("\nEnter a tracking code to remove: ");
            string removeCode = Console.ReadLine();
            bool isRemoved = center.RemoveShipment(removeCode);

            Console.WriteLine(isRemoved
                ? $"Shipment '{removeCode}' removed successfully."
                : $"Shipment '{removeCode}' was not found.");

            Console.WriteLine("\nRemaining shipments:");
            center.PrintAllShipments();
        }

        private static (string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) ReadBaseShipmentData()
        {
            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            decimal weight = ReadDecimal("Weight: ");
            decimal deliveryFee = ReadDecimal("Delivery Fee: ");
            DeliveryAddress destination = ReadAddressFromUser();

            return (trackingCode, description, weight, deliveryFee, destination);
        }

        private static StandardShipment ReadStandardShipmentFromUser()
        {
            var baseData = ReadBaseShipmentData();
            return new StandardShipment(
                baseData.trackingCode,
                baseData.description,
                baseData.weight,
                baseData.deliveryFee,
                baseData.destination);
        }

        private static ExpressShipment ReadExpressShipmentFromUser()
        {
            var baseData = ReadBaseShipmentData();
            decimal extraFee = ReadDecimal("Extra Fee: ");

            return new ExpressShipment(
                baseData.trackingCode,
                baseData.description,
                baseData.weight,
                baseData.deliveryFee,
                baseData.destination,
                extraFee);
        }

        private static InternationalShipment ReadInternationalShipmentFromUser()
        {
            var baseData = ReadBaseShipmentData();

            Console.Write("Destination Country: ");
            string country = Console.ReadLine();

            decimal customsFee = ReadDecimal("Customs Fee: ");

            return new InternationalShipment(
                baseData.trackingCode,
                baseData.description,
                baseData.weight,
                baseData.deliveryFee,
                baseData.destination,
                country,
                customsFee);
        }

        private static DeliveryAddress ReadAddressFromUser()
        {
            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            int buildingNumber = ReadInt("Building Number: ");

            return new DeliveryAddress(city, street, buildingNumber);
        }

        private static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                {
                    return value;
                }
                Console.WriteLine("Invalid number. Please try again.");
            }
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    return value;
                }
                Console.WriteLine("Invalid integer. Please try again.");
            }
        }

            #endregion
    }
    
}
