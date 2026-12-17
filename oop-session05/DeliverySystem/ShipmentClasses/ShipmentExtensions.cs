using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05.DeliverySystem.ShipmentClasses
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary (this Shipment shipment)
        {
            return $"{shipment.TrackingCode} | {shipment.GetType().Name.Replace("Shipment","")} | {shipment.Weight} KG | {shipment.TrackingStatus}";

        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment.TrackingStatus == "Delivered")
                return true;
            else
                return false;
        }
    }
}
