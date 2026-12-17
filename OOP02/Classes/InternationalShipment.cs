using OOP02.Structs;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.Classes
{
    internal class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _destinationCountry = !string.IsNullOrWhiteSpace(destinationCountry)
                ? destinationCountry
                : "Unknown";
            _customsFee = customsFee >= 0 ? customsFee : 0m;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("=== Standard Customs Report ===");
            Console.WriteLine($"Tracking Code     : {TrackingCode}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Weight            : {Weight} kg");
            Console.WriteLine($"Customs Fee       : {CustomsFee}");
            Console.WriteLine($"Estimated Cost    : {EstimatedCost}");
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee       : {CustomsFee}");
        }
    }
}