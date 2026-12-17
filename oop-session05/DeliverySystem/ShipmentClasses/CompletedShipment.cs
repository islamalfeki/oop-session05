using oop_session05.DeliverySystem.DeliveryCenterClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05.DeliverySystem.ShipmentClasses
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination):base(trackingCode, description , weight,deliveryFee, destination)
        {

        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Completed";
        }

        public override void PrintShipment()
        {
            Console.WriteLine();
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
    }
}
