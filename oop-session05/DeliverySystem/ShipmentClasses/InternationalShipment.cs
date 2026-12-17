using oop_session05.DeliverySystem.DeliveryCenterClasses;
using oop_session05.DeliverySystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05.DeliverySystem.ShipmentClasses
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
		private string destinationCountry = "Unknown";
		private decimal customsFee;

		public string DestinationCountry
		{
			get { return destinationCountry; }
			set
			{
				if(!string.IsNullOrWhiteSpace(value))
					destinationCountry = value;

			}
		}


		public decimal CustomsFee
		{
			get { return customsFee; }
			set
			{
				if (value >= 0)
					customsFee = value;
			}
		}

        //public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee ;

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination , string destinationCountry, decimal customsFee, string trackingStatus = "Delivered") 
			: base (trackingCode , description, weight, deliveryFee, destination , trackingStatus)
        {
            DestinationCountry = destinationCountry;
			CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {

            Console.WriteLine();
            Console.WriteLine($"International Shipment");
            Console.WriteLine();
            Console.WriteLine($"Traking Code : {TrackingCode}");
            //Console.WriteLine($"Description : {Description}");
            //Console.WriteLine($"Weight : {Weight} KG");
            //Console.WriteLine($"Delivery Fee : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country : {DestinationCountry} ");
            //Console.WriteLine($"Customs Fee : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }

		public virtual void GenerateCustomsReport()
		{
            Console.WriteLine("--- Customs Report ---");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Country       : {DestinationCountry}");
            Console.WriteLine($"Customs Fee   : {CustomsFee}");
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered";
        }

        public decimal CalculateInsurance()
        {
            return 0.12m * EstimatedCost;
        }

    }
}
