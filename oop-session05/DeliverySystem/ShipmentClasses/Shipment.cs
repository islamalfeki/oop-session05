using oop_session05.DeliverySystem.DeliveryCenterClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05.DeliverySystem.ShipmentClasses
{
    internal abstract partial class Shipment
    {
        #region Attributes
        private string trackingCode = "Unknown";
        private string description = "Unknown";
        private decimal weight;
        private decimal deliveryFee;
        private static int totalShipmentsCreated ;
        #endregion

        #region Properties

        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        // abstract property
        public abstract decimal EstimatedCost { get;  }

    
        #endregion

        #region CTORs
        public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 1))
        {
        }

        public Shipment(string trackingCode , string description , decimal weight , decimal deliveryFee , DeliveryAddress destination , string trackingStatus = "In Transit") 
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            TrackingStatus = trackingStatus;
            totalShipmentsCreated++;
        }

        static Shipment()
        {
            totalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized ");
        }

        #endregion

        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // abstract method
        public abstract void PrintShipment();
       

        // Method Overloading
        public void UpdateWeight(decimal newWeight)
        {
           Weight = newWeight; 
        }

        public void UpdateWeight (decimal newWeight , decimal extraPackingWeight)
        {
            if (extraPackingWeight < 0)
                return;

            Weight = newWeight + extraPackingWeight;
        }

        public Shipment CopyShipment()
        {
            return ShallowCopy();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();

            copy.Destination = Destination.Clone();

            return copy;
        }

        public static int GetTotalShipmentsCreated() 
        {  
            return totalShipmentsCreated; 
        }

        // partial method

         partial void OnTrackingStatusChanged(string newStatus);

        #endregion

    }
}
