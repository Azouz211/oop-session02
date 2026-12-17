using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.Classes
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("No shipment provided.");
                return;
            }

            shipment.PrintShipment();
        }
    }
}