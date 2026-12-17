using OOP02.Classes;
using OOP02.Structs;
using System.Security.AccessControl;

namespace OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Assignment 02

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

            //    Console.Write("Enter Delivery Center Name: ");
            //    string centerName = Console.ReadLine();
            //    DeliveryCenter center = new DeliveryCenter(centerName);

            //    Console.WriteLine("\n--- Enter Standard Shipment Details ---");
            //    StandardShipment standardShipment = ReadStandardShipmentFromUser();

            //    Console.WriteLine("\n--- Enter Express Shipment Details ---");
            //    ExpressShipment expressShipment = ReadExpressShipmentFromUser();

            //    Console.WriteLine("\n--- Enter International Shipment Details ---");
            //    InternationalShipment internationalShipment = ReadInternationalShipmentFromUser();

            //    center.AddShipment(standardShipment);
            //    center.AddShipment(expressShipment);
            //    center.AddShipment(internationalShipment);

            //    Console.WriteLine();
            //    center.PrintAllShipments();

            //    Console.Write("\nEnter a tracking code to search: ");
            //    string searchCode = Console.ReadLine();
            //    Shipment foundShipment = center[searchCode];

            //    if (foundShipment != null)
            //    {
            //        Console.WriteLine("\nShipment found:");
            //        foundShipment.PrintShipment();
            //    }
            //    else
            //    {
            //        Console.WriteLine($"\nNo shipment found with tracking code '{searchCode}'.");
            //    }

            //    Console.Write("\nEnter a tracking code to remove: ");
            //    string removeCode = Console.ReadLine();
            //    bool isRemoved = center.RemoveShipment(removeCode);

            //    Console.WriteLine(isRemoved
            //        ? $"Shipment '{removeCode}' removed successfully."
            //        : $"Shipment '{removeCode}' was not found.");

            //    Console.WriteLine("\nRemaining shipments:");
            //    center.PrintAllShipments();
            //}

            //private static (string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) ReadBaseShipmentData()
            //{
            //    Console.Write("Tracking Code: ");
            //    string trackingCode = Console.ReadLine();

            //    Console.Write("Description: ");
            //    string description = Console.ReadLine();

            //    decimal weight = ReadDecimal("Weight: ");
            //    decimal deliveryFee = ReadDecimal("Delivery Fee: ");
            //    DeliveryAddress destination = ReadAddressFromUser();

            //    return (trackingCode, description, weight, deliveryFee, destination);
            //}

            //private static StandardShipment ReadStandardShipmentFromUser()
            //{
            //    var baseData = ReadBaseShipmentData();
            //    return new StandardShipment(
            //        baseData.trackingCode,
            //        baseData.description,
            //        baseData.weight,
            //        baseData.deliveryFee,
            //        baseData.destination);
            //}

            //private static ExpressShipment ReadExpressShipmentFromUser()
            //{
            //    var baseData = ReadBaseShipmentData();
            //    decimal extraFee = ReadDecimal("Extra Fee: ");

            //    return new ExpressShipment(
            //        baseData.trackingCode,
            //        baseData.description,
            //        baseData.weight,
            //        baseData.deliveryFee,
            //        baseData.destination,
            //        extraFee);
            //}

            //private static InternationalShipment ReadInternationalShipmentFromUser()
            //{
            //    var baseData = ReadBaseShipmentData();

            //    Console.Write("Destination Country: ");
            //    string country = Console.ReadLine();

            //    decimal customsFee = ReadDecimal("Customs Fee: ");

            //    return new InternationalShipment(
            //        baseData.trackingCode,
            //        baseData.description,
            //        baseData.weight,
            //        baseData.deliveryFee,
            //        baseData.destination,
            //        country,
            //        customsFee);
            //}

            //private static DeliveryAddress ReadAddressFromUser()
            //{
            //    Console.Write("City: ");
            //    string city = Console.ReadLine();

            //    Console.Write("Street: ");
            //    string street = Console.ReadLine();

            //    int buildingNumber = ReadInt("Building Number: ");

            //    return new DeliveryAddress(city, street, buildingNumber);
            //}

            //private static decimal ReadDecimal(string prompt)
            //{
            //    while (true)
            //    {
            //        Console.Write(prompt);
            //        if (decimal.TryParse(Console.ReadLine(), out decimal value))
            //        {
            //            return value;
            //        }
            //        Console.WriteLine("Invalid number. Please try again.");
            //    }
            //}

            //private static int ReadInt(string prompt)
            //{
            //    while (true)
            //    {
            //        Console.Write(prompt);
            //        if (int.TryParse(Console.ReadLine(), out int value))
            //        {
            //            return value;
            //        }
            //        Console.WriteLine("Invalid integer. Please try again.");
            //    }
            //}

            #endregion

            #endregion

            #region Assignment 3 

            #region Part 01 — Theoretical Questions

            #region Q 1 

            //a)
            //Method Overloading: Same class, same method name, different parameters (count, type, or order).
            //Resolved at compile time for convenience with varied inputs.

            //Method Overriding: Subclass replaces a superclass method using the exact same name and parameters.
            //Resolved at runtime to customize inherited behavior.

            //b)
            /*
             * Static Binding (Early): Resolved at compile time based on the variable's declared type.
             * Faster, fixed, and used for method overloading, static/private, or non-virtual methods.
             * 
             * 
             *  Dynamic Binding (Late): Resolved at runtime based on the actual object in memory.
             *  Flexible, slight lookup overhead, and used for method overriding (virtual/override).
             * 
             */


            #endregion

            #region Q 2 
            /*
             * a) Stops inheritance: A sealed class cannot be subclassed, locking down its behavior and design contracts.
             * 
             * b) sealed Class:
             *      Blocks all inheritance—no class can inherit from it at all.
             *
             *   sealed Method :
             *         Allows the class to be inherited, but stops further subclasses from overriding that specific method again.
             * 
             * c) sealed method terminates the override chain so deeper subclasses cannot change that specific implementation.
             * Why: It protects critical mid-hierarchy logic from being bypassed and lets the compiler treat that override as final.
             * 
             * 
             */


            #endregion

            #endregion

            #region Part 02 — Practical

            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");

            DeliveryCenter center = new DeliveryCenter("Main Delivery Center");
            center.AssignedDriver = driver;

            DeliveryAddress standardAddress = new DeliveryAddress("Cairo", "Tahrir St", 10);
            StandardShipment standardShipment = new StandardShipment(
                "SH001",
                "Laptop",
                3m,
                80m,
                standardAddress);

            DeliveryAddress expressAddress = new DeliveryAddress("Giza", "Nile St", 25);
            ExpressShipment expressShipment = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2m,
                60m,
                expressAddress,
                30m);

            DeliveryAddress intlAddress = new DeliveryAddress("Berlin", "Alexanderplatz", 5);
            InternationalShipment intlShipment = new InternationalShipment(
                "SH003",
                "Television",
                8m,
                120m,
                intlAddress,
                "Germany",
                100m);

            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(intlShipment);

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Driver : {center.AssignedDriver.FullName}");
            Console.WriteLine("------------------------------------------");

            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {standardShipment.TrackingCode}");
            Console.WriteLine($"Description : {standardShipment.Description}");
            Console.WriteLine($"Weight : {standardShipment.Weight} KG");
            Console.WriteLine($"Delivery Fee : {standardShipment.DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {standardShipment.EstimatedCost} EGP");
            Console.WriteLine("------------------------------------------");

            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {expressShipment.TrackingCode}");
            Console.WriteLine($"Description : {expressShipment.Description}");
            Console.WriteLine($"Weight : {expressShipment.Weight} KG");
            Console.WriteLine($"Delivery Fee : {expressShipment.DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee : {expressShipment.ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {expressShipment.EstimatedCost} EGP");
            Console.WriteLine("------------------------------------------");

            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code : {intlShipment.TrackingCode}");
            Console.WriteLine($"Description : {intlShipment.Description}");
            Console.WriteLine($"Weight : {intlShipment.Weight} KG");
            Console.WriteLine($"Delivery Fee : {intlShipment.DeliveryFee} EGP");
            Console.WriteLine($"Destination Country : {intlShipment.DestinationCountry}");
            Console.WriteLine($"Customs Fee : {intlShipment.CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost : {intlShipment.EstimatedCost} EGP");

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine("Standard Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine("Express Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(intlShipment);
            Console.WriteLine("International Shipment Printed Successfully.");

            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine($"Original Weight : {standardShipment.Weight} KG");
            standardShipment.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight : {standardShipment.Weight} KG");
            standardShipment.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standardShipment.Weight} KG");

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");
            CompletedShipment completedShipment = new CompletedShipment(
                "SH004",
                "Documents",
                1m,
                40m,
                standardAddress,
                driver.FullName);

            Shipment[] shipments =
            [
                standardShipment,
                expressShipment,
                intlShipment,
                completedShipment
            ];

            foreach (Shipment shipment in shipments)
            {
                if (shipment is StandardShipment)
                {
                    Console.WriteLine("Standard Shipment...");
                }
                else if (shipment is ExpressShipment)
                {
                    Console.WriteLine("Express Shipment...");
                }
                else if (shipment is InternationalShipment)
                {
                    Console.WriteLine("International Shipment...");
                }
                else if (shipment is CompletedShipment)
                {
                    Console.WriteLine("Completed Shipment...");
                }
            }

            Console.WriteLine("=========================================");

            #endregion

            #endregion
        }

    }
}
