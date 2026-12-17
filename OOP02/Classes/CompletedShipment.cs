using OOP02.Structs;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.Classes
{
    internal sealed class CompletedShipment : Shipment
    {
        private string _deliveredBy;
        private DateTime _completedAt;

        public string DeliveredBy
        {
            get => _deliveredBy;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _deliveredBy = value;
                }
            }
        }

        public DateTime CompletedAt
        {
            get => _completedAt;
            set
            {
                if (value != default)
                {
                    _completedAt = value;
                }
            }
        }

        public CompletedShipment(string trackingCode)
            : base(trackingCode)
        {
            _deliveredBy = "Unknown";
            _completedAt = DateTime.Now;
        }

        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string deliveredBy = "Unknown",
            DateTime completedAt = default)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _deliveredBy = !string.IsNullOrWhiteSpace(deliveredBy) ? deliveredBy : "Unknown";
            _completedAt = completedAt != default ? completedAt : DateTime.Now;
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Status        : Completed");
            Console.WriteLine($"Delivered By  : {DeliveredBy}");
            Console.WriteLine($"Completed At  : {CompletedAt:yyyy-MM-dd HH:mm}");
        }
    }
}