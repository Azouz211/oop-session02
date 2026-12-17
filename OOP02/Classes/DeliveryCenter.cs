using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.Classes
{
    internal class DeliveryCenter
    {
        private readonly Shipment[] _shipments = new Shipment[20];
        private int _count = 0;

        public string CenterName { get; set; }

        public Driver AssignedDriver { get; set; }

        public int Count => _count;

        public DeliveryCenter(string centerName, Driver assignedDriver = null)
        {
            CenterName = !string.IsNullOrWhiteSpace(centerName) ? centerName : "Default Center";
            AssignedDriver = assignedDriver;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException("Shipment index is out of range.");
                }
                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException("Shipment index is out of range.");
                }
                if (value != null)
                {
                    _shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                int idx = FindIndexByTrackingCode(trackingCode);
                return idx >= 0 ? _shipments[idx] : null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || _count >= _shipments.Length)
            {
                return false;
            }

            if (FindIndexByTrackingCode(shipment.TrackingCode) >= 0)
            {
                return false;
            }

            _shipments[_count] = shipment;
            _count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            int index = FindIndexByTrackingCode(trackingCode);
            if (index < 0)
            {
                return false;
            }

            for (int i = index; i < _count - 1; i++)
            {
                _shipments[i] = _shipments[i + 1];
            }

            _shipments[_count - 1] = null;
            _count--;
            return true;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"=== Delivery Center: {CenterName} ({_count}/{_shipments.Length}) ===");

            if (AssignedDriver != null)
            {
                Console.WriteLine($"Driver        : {AssignedDriver.FullName} (ID: {AssignedDriver.DriverId}, Phone: {AssignedDriver.PhoneNumber})");
            }

            if (_count == 0)
            {
                Console.WriteLine("No shipments currently stored.");
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                Shipment shipment = _shipments[i];
                Console.WriteLine($"--- Shipment #{i + 1} ---");
                shipment.PrintShipment();
            }
        }

        private int FindIndexByTrackingCode(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return -1;
            }

            for (int i = 0; i < _count; i++)
            {
                if (string.Equals(_shipments[i]?.TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }
    }
}