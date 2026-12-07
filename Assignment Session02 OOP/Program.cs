using Assignment_Session02_OOP.From_Previous_Assignment;
using Assignment_Session02_OOP.Shipments_Types;
using System.Threading.Channels;
using static Assignment_Session02_OOP.Inputs;

namespace Assignment_Session02_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Theoretical Questions 
            #region Q1

            // 1)
            // class -> Reference Type , Can inhertance inside it , If i created Paramtered Constructor Compiler will neglect Parameterless Constructor
            // Struct -> Value Type , Can't inhertance inside it , If i created Paramtered Constructor Compiler won't neglect Parameterless Constructor

            // 2)
            // Because Class Support Inhertance , Passing Reference is cheap so for large it will be better

            #endregion

            #region Q2

            // 1) Shipment
            // 2) ExpressShipment
            // 3) TrackingCode
            // 4) Reuseabily , Less Code 

            #endregion
            #endregion


            #region Practical Questions
            Console.WriteLine("---------------------------- Practical Questions -------------------------");

            DelivaryCenter delivaryCenter = new DelivaryCenter();
            
            string? centerName;
            do
            {
                Console.Write("Enter Center Name: ");
                centerName = Console.ReadLine();

            } while (string.IsNullOrWhiteSpace(centerName));
            delivaryCenter.CenterName = centerName;

            Console.WriteLine();

            #region Inputs

            Console.WriteLine("------------------------------ Standard Shipment -----------------------");

            StandardShipment standardShipment = new StandardShipment(
                ReadString("Enter Tracking Code: "), ReadString("Enter Description: "), ReadDecimal("Enter Weight: ")
                , ReadDecimal("Enter Delivery Fee: "), ReadAddress());


            Console.WriteLine("------------------------------ Express Shipment -----------------------");

            ExpressShipment expressShipment = new ExpressShipment(
                ReadString("Enter Tracking Code: "), ReadString("Enter Description: "), ReadDecimal("Enter Weight: ")
                , ReadDecimal("Enter Delivery Fee: "), ReadAddress() , ReadDecimal("Enter Extra Fee: " , true));


            Console.WriteLine("------------------------------ International Shipment -----------------------");

            InternationalShipment internationalShipment = new InternationalShipment(
                ReadString("Enter Tracking Code: "), ReadString("Enter Description: "), ReadDecimal("Enter Weight: ")
                , ReadDecimal("Enter Delivery Fee: "), ReadAddress() , ReadString("Enter Destination Country: ") , ReadDecimal("Enter CustomFee: " , true));

            #endregion

            delivaryCenter.AddShipment(standardShipment);
            delivaryCenter.AddShipment(expressShipment);
            delivaryCenter.AddShipment(internationalShipment);
            Console.WriteLine();

            delivaryCenter.PrintAllShipments();
            Console.WriteLine();
            
            string searchCode = ReadString("Enter Tracking Code For Search: ");
            Shipment? found = delivaryCenter[searchCode];
            if (found != null)
            {
                Console.WriteLine($"Found Shipment with Tracking code {searchCode}");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine($"There is no Shipment with tracking code {searchCode}");
            }
            Console.WriteLine();

            string removeShipment = ReadString("Enter Tracking Code To Remove: ");
            Console.WriteLine(delivaryCenter.RemoveShipment(removeShipment) ? "Removed Successfully" : "Not Found");

            Console.WriteLine();

            delivaryCenter.PrintAllShipments();
            Console.WriteLine();
            #endregion

        }
    }
}
