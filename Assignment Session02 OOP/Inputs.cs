using Assignment_Session02_OOP.From_Previous_Assignment;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session02_OOP
{
    static class Inputs
    {
        public static string ReadString(string msg)
        {
            string? input;
            do
            {
                Console.Write(msg);
                input = Console.ReadLine();

            }while(string.IsNullOrWhiteSpace(input));
            return input;
        }
        public static decimal ReadDecimal(string msg , bool allowzeros = false)
        {
            decimal input;
            bool isParsed;
            do
            {
                Console.Write(msg);
                isParsed = decimal.TryParse(Console.ReadLine(), out input);
            } while (!isParsed || input < 0 || (!allowzeros && input == 0));
            return input;
        }

        public static int ReadInt(string msg)
        {
            int input;
            bool isParsed;
            do
            {
                Console.Write(msg);
                isParsed = int.TryParse(Console.ReadLine(), out input);
            } while (!isParsed || input <= 0);
            return input;
        }

        public static DeliveryAddress ReadAddress()
        {
            string city = ReadString("Enter Your City: ");
            string street = ReadString("Enter Your Street: ");
            int building = ReadInt("Enter Your Building Number: ");
            return new DeliveryAddress(city, street, building);
        }


    }
}
