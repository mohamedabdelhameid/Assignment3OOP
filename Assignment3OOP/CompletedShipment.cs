using Assignment1OOP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3OOP
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, double weight, decimal deliveryFee, string city, string street, int buildingNum)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNum)
        { }
    
    }
}
