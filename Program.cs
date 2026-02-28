using System;
using System.Net;
using System.Numerics;
using System.Xml.Linq;

namespace SupplyManagement_Procurement
{
    internal class Program
    {
        static void Main(string[] args)
        {

            
            Console.WriteLine("PROCUREMENT");

            Console.WriteLine("=======================================================");
            Console.WriteLine("Proceeding to Supply Management Section (yes/no)...");
            Console.WriteLine("=======================================================");
            string Opt = Console.ReadLine();

            while (Opt == "yes")
            {
                Console.WriteLine("\nSUPPLY MANAGEMENT OPTION:");
                Console.WriteLine("\nA — Item's Availability: ");
                Console.WriteLine("\nB — Purchase: ");
                Console.WriteLine("\nC — Suppliers: ");

                Console.Write("\nOption: ");
                string click = Console.ReadLine();

                if (click == "A")
                {
                    ItemsAvail();
                    continue;
                }
                else if (click == "B")
                {
                    Purchase();
                    continue;
                }
                else if (click == "C")
                {
                    Suppliers();
                    continue;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please try again.");
                    break;
                }




            }
        }


        static void ItemsAvail()
        {
            //ADD HERE
            //    ITEM NAME
            //    QUANTITY AVAILABLE
            //    PRICE

            //Console.WriteLine("\nMENU:");
            //Console.WriteLine("\nA — Search for item name");
            //Console.WriteLine("\nB - Find quantity availability");
            //Console.WriteLine("\nC - Determine ");


            Console.WriteLine("\nCATEGORY:");
            Console.WriteLine("\nF — Fresh Produce");
            Console.WriteLine("\nP — Protein");
            Console.WriteLine("\nC - Canned Goods");

            Console.Write("\nOption: ");
            string click = Console.ReadLine();

            if (click == "F")
            {

                List<String> sampleFreshProd;
                sampleFreshProd = new List<String>() { "Fruits", "Vegetables" };

                foreach (var log in sampleFreshProd)
                {
                    Console.WriteLine(log);
                }

            }
            else if (click == "P")
            {

                List<String> sampleProtein;
                sampleProtein = new List<String>() { "Meat", "Fish", "Eggs" };

                foreach (var log in sampleProtein)
                {
                    Console.WriteLine(log);
                }

            }
            else if (click == "C")
            {

                List<String> sampleCanned;
                sampleCanned = new List<String>() { "Sardines", "Pork Goods", "Beef Goods" };

                foreach (var log in sampleCanned)
                {
                    Console.WriteLine(log);
                }

            }


        }

        static void Purchase()
        {
            //Output = List of Items
            //C - Create a New Item
            //R - Searching / Finding an Item
            //U - Add an item
            //D - DeleteDirectoryOption

        }

        static void Suppliers()
        {
            //Output = Name of Suppliers
            //
            //Name
            //- Contact info(phone, email, address)
            //- Optional: List of items they supply
            //Operations:
            //• Add a new vendor (name, contact)
            //• Update vendor info
            //• Delete a vendor
            //• Search / view vendor details

            Console.WriteLine("\nMENU:");
            Console.WriteLine("\nA - Add ");
            Console.WriteLine("\nP — Protein");
            Console.WriteLine("\nC - Canned Goods");

            Console.Write("\nOption: ");
            string click = Console.ReadLine();


        }




    }
}