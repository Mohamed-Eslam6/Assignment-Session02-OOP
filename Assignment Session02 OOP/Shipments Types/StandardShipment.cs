using Assignment_Session02_OOP.From_Previous_Assignment;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session02_OOP.Shipments_Types
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingcode , string description , decimal weight , decimal deliveryfee , DeliveryAddress destination) 
            : base(trackingcode, description, weight, deliveryfee, destination)
        {
            
        }
        public override void PrintShipment()
        {
            Console.WriteLine("\n------------------------------ Standard Shipment -----------------------------\n");
            base.PrintShipment();
        }
    }
}
