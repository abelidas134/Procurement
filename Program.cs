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
                Console.WriteLine("============================");
                Console.WriteLine("\nSUPPLY MANAGEMENT OPTION:");
                Console.WriteLine("\nA — Item's Availability: ");
                Console.WriteLine("\nB — Purchase: ");
                Console.WriteLine("\nC — Suppliers: ");

                //METHOD!
                Console.Write("\nOption: ");
                string click = Console.ReadLine();

                if (click == "A")
                {
                    ItemsAvail();
                    break;
                }
                else if (click == "B")
                {
                    Purchase();
                    break;
                }
                else if (click == "C")
                {
                    Suppliers();
                    break;
                }
                else
                {
                    //METHOD!
                    Console.WriteLine("Invalid input. Please try again.");
                    break;
                }




            }
        }

        static void click ()
        {
            Console.Write("\nOption: ");
            string click = Console.ReadLine();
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

            //METHOD!
            Console.Write("\nOption: ");
            string click = Console.ReadLine();

            if (click == "F")
            {

                List<String> sampleFreshProd;
                sampleFreshProd = new List<String>() { "Fruits", "Vegetables" };

                //METHOD!
                foreach (var log in sampleFreshProd)
                {
                    Console.WriteLine(log);
                }

            }
            else if (click == "P")
            {

                List<String> sampleProtein;
                sampleProtein = new List<String>() { "Meat", "Fish", "Eggs" };

                //METHOD!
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

            Console.WriteLine("===============");
            Console.WriteLine("\nMENU:");
            Console.WriteLine("\nA - Add Supplier");
            Console.WriteLine("\nB - Update Supplier's Info");
            Console.WriteLine("\nC - Delete a Supplier's Info");
            Console.WriteLine("\nD - Search/View for Suppliers");

            Console.Write("\nOption: ");
            string click = Console.ReadLine();

            if (click=="A")
            {
                Console.WriteLine("===============");
                Console.WriteLine("\nADDING SUPPLIER:");
                List<String> supplierNames = new List<String>();
                List<String> supplierNumbers = new List<String>();
                List<String> supplierEmails= new List<String>();
                List<String> supplierAddresses = new List<String>();

                Console.Write("\nName: ");
                string nameSupplier = Console.ReadLine();
                Console.Write("\nContact Number: ");
                string numberSupplier = Console.ReadLine();
                Console.Write("\nEmail Address: ");
                string emailSupplier = Console.ReadLine();
                Console.Write("\nHome Address: ");
                string addressSupplier = Console.ReadLine();

                if (nameSupplier !=null && numberSupplier !=null && emailSupplier != null && addressSupplier !=null)
                {
                    supplierNames.Add(nameSupplier);
                    supplierNumbers.Add(numberSupplier);
                    supplierEmails.Add(emailSupplier);
                    supplierAddresses.Add(addressSupplier);

                    foreach (var log in supplierNames)
                    {
                        Console.WriteLine("Supplier Names: "+log);
                    }
                    foreach (var log in supplierNumbers)
                    {
                        Console.WriteLine("Supplier Numbers: " + log);
                    }
                    foreach (var log in supplierEmails)
                    {
                        Console.WriteLine("Supplier Emails: " + log);
                    }

                    foreach (var log in supplierAddresses)
                    {
                        Console.WriteLine("Supplier Addresses: " + log);
                    }

                } else
                {
                    Console.WriteLine("Inputs must be complete! Try Again");
                }


            }
            


        }




    }
}