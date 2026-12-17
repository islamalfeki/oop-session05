using oop_session05.DeliverySystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05.DeliverySystem.DeliveryCenterClasses
{
    internal static class DeliveryReport
    {
       public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance (IInsurable shipment)
        {
            string name = shipment.GetType().Name.Replace("Shipment", " Shipment");
            Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():F2} EGP");
        }
    }
}
