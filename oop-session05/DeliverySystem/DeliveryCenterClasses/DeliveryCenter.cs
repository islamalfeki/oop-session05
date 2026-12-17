using oop_session05.DeliverySystem.Interfaces;
using oop_session05.DeliverySystem.ShipmentClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05.DeliverySystem.DeliveryCenterClasses
{
    internal class DeliveryCenter
    {
        private string centerName = "Unknown";
        public Driver? Driver { get; set; }  

        private Shipment?[] Shipments = new Shipment[20] ;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    centerName = value;
            }
        }


        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= Shipments.Length)
                {
                    return null;
                }
                else
                    return Shipments[index];
            }
            set
            {
                if (index < 0 || index >= Shipments.Length)
                    return;
                Shipments[index] = value;
            }
        }

        public  Shipment? this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;
                for ( int i = 0 ; i < Shipments.Length ; i++)
                {
                    if (Shipments[i] != null && Shipments[i]!.TrackingCode == trackingCode)
                    {

                        return Shipments[i];
                    }
                }
              return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0 ;i < Shipments.Length; i++)
            {
                if (Shipments[i] == null)
                {
                    Shipments[i] = shipment;
                    return true;
                }

            }
            return false;

        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;
            for ( int i = 0 ; i<Shipments.Length; i++)
            {
                if (Shipments[i] != null && Shipments[i]!.TrackingCode == trackingCode)
                {
                    Shipments[i] = null;
                    return true;
                }
                   
            }
            return false;
                
        }


        public void PrintAllShipments()
        {
            foreach(Shipment? shipment in Shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine();
                    Console.WriteLine("-----------------------------------------------------------");

                }
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (ITrackable? shipment in Shipments)
            {
                if(shipment != null) 
                { 
                    DeliveryReport.PrintShipment(shipment);
                    Console.WriteLine();
                }
            }
        }

        public void PrintInsuranceCost ()
        {
            foreach(IInsurable? shipment in Shipments)
            {
                if (shipment != null)
                {
                    DeliveryReport.PrintInsurance(shipment);
                    Console.WriteLine();
                }
            }
        }
    }   
}
