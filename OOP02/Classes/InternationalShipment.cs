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

        public InternationalShipment(string trackingCode,string description,decimal weight,decimal deliveryFee,DeliveryAddress destination,string destinationCountry,decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _destinationCountry = !string.IsNullOrWhiteSpace(destinationCountry)
                ? destinationCountry
                : "Unknown";
            _customsFee = customsFee >= 0 ? customsFee : 0m;
        }
    }
}
