using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05.DeliverySystem.DeliveryCenterClasses
{
    internal class DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city , string street , int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber= buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber}, {Street}, {City}";
        }

        public DeliveryAddress Clone()
        {
            return new DeliveryAddress(City, Street, BuildingNumber);
        }
    }
}
