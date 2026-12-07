using Assignment_Session02_OOP.From_Previous_Assignment;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session02_OOP.Shipments_Types
{
    class InternationalShipment : Shipment
    {
        private decimal customFee;
        private string destinationCountry;
        public string DestinationCountry {
            get => destinationCountry;
            set {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Destination Country Can't be Null or WhiteSpace");
                }
                destinationCountry = value;
            }
        }
        public decimal CustomsFee {
            get => customFee;
            set
            {
                if (value < 0) throw new ArgumentException("Custom Fee Must be >= Zero");
                customFee = value;
            }
        }
        public override decimal EstimatedCost => DeliveryFee + (5 * Weight) + CustomsFee;
        public InternationalShipment(string trackingcode, string description, decimal weight, decimal deliveryfee , DeliveryAddress destination , string destinationcountury , decimal customfee)
            : base(trackingcode , description , weight , deliveryfee , destination)
        {
            DestinationCountry = destinationcountury;
            CustomsFee = customfee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("\n----------------------------- International Shipment ----------------------\n");
            base.PrintShipment();
        }
    }

}
