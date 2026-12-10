using Assignment1OOP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2OOP
{
    internal class StandardShipment : Shipment
    {

        

        public StandardShipment(string TrackingCode , string Description, double Weight, decimal DeliveryFee, string city, string street, int buildingNum) : base(TrackingCode, Description, Weight, DeliveryFee, city, street, buildingNum)
        {

        }
        
        public override void PrintShipment()
        {
            
            Console.WriteLine($"tracking code : {TrackingCode}");
            Console.WriteLine($"description : {Description}");
            Console.WriteLine($"weight : {Weight}");
            Console.WriteLine($"deliveryFee : {DeliveryFee}");
            Console.WriteLine($"estimatedCost : {EstimatedCost}");
        }
    }
}
