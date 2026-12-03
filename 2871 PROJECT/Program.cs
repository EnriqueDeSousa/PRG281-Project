using _2871PROJECT;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PRG281_Project
{
    enum Menu
    {
        View_Inventory = 1,
        Add_Item,
        Remove_Item,
        Search_Item,
        Exit
    }

    enum SearchMenu
    {
        ID = 1,
        Name,
        Quantity,
        Price
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the inventory management system!\nPlease enter the admin password.\nIf you are not an admin, please enter 'guest'.");
            string password = Console.ReadLine();

            string userRole = "";
            if (password == "admin1234")
            {
                userRole = "admin";
                Console.WriteLine("Welcome Admin!");
                Console.ReadLine();
            }
            else if (password == "guest")
            {
                userRole = "guest";
                Console.WriteLine("Welcome Guest!");
                Console.ReadLine();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid input.");
                Console.ResetColor();
                Console.ReadLine();
            }

            if (userRole == "admin" || userRole == "guest")
            {
                bool exit = false;
                while (!exit)
                {
                    Console.Clear();
                    Console.WriteLine("=== Inventory Management System ===");
                    foreach (Menu menu in Enum.GetValues(typeof(Menu)))
                    {
                        string output = menu.ToString().Replace("_", " ");
                        Console.WriteLine($"{(int)menu}. {output}");
                    }

                    Console.Write("Select an option: ");
                    int choice = int.Parse(Console.ReadLine());
                    InventoryManager im = new InventoryManager();

                    switch (choice)
                    {
                        case 1:
                            im.ViewItems();
                            break;
                        case 2:
                            if (userRole == "admin")
                            {
                                im.AddItem();
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("You do not have permissions to perform this action.");
                                Console.ResetColor();
                            }
                            break;
                        case 3:
                            if (userRole == "admin")
                            {
                                im.RemoveItem();
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("You do not have permissions to perform this action.");
                                Console.ResetColor();
                            }
                            break;
                        case 4:
                            if (userRole == "admin")
                            {
                                im.SearchItem();
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("You do not have permissions to perform this action.");
                                Console.ResetColor();
                            }
                            break;
                        case 5:
                            exit = true;
                            Console.WriteLine("Exiting system...");
                            break;
                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }

                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
            }
        }
    }
}

