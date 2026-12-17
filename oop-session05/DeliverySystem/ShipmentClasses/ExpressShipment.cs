using oop_session05.DeliverySystem.DeliveryCenterClasses;
using oop_session05.DeliverySystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05.DeliverySystem.ShipmentClasses
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set { 
                if (value >=0 ) 
                    extraFee = value;
                ; }
        }


        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee, string trackingStatus = "Out For Delivery") : base(trackingCode, description, weight, deliveryFee, destination, trackingStatus)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {

            Console.WriteLine();
            Console.WriteLine($"Express Shipment");
            Console.WriteLine();
            Console.WriteLine($"Traking Code : {TrackingCode}");
            //Console.WriteLine($"Description : {Description}");
            //Console.WriteLine($"Weight : {Weight} KG");
            //Console.WriteLine($"Delivery Fee : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }

        public override string GetTrackingStatus()
        {
           return $"Shipment {TrackingCode} is Out For Deliverey";
        }

        public decimal CalculateInsurance()
        {
            return 0.08m * EstimatedCost;
        }

    }
}
