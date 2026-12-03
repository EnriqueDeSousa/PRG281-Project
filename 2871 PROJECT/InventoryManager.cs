using PRG281_Project;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _2871PROJECT
{
    public class InventoryManager : IInventoryOperations
    {
        public event InventoryUpdateHandler OnInventoryUpdated;

        static List<Item> itemList = new List<Item>();

        public void AddItem()
        {
            bool end = false;

            while (!end)
            {
                Console.Clear();
                Console.WriteLine("Do you want to add a new item? (y/n)");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "y":
                        Console.WriteLine("=== ADD ITEM ===");

                        try
                        {
                            Console.WriteLine("Enter the ID of the item:");
                            int itemID = int.Parse(Console.ReadLine());

                            Console.WriteLine("Enter the name of the item:");
                            string itemName = Console.ReadLine();

                            foreach (var item in itemList)
                            {
                                if (itemID == item.ItemId || itemName == item.Name) throw new DuplicateItemException();
                            }

                            Console.WriteLine($"Enter the number of {itemName}s being added:");
                            int itemQuantity = int.Parse(Console.ReadLine());

                            Console.WriteLine("Enter the price of the item:");
                            double itemPrice = double.Parse(Console.ReadLine());

                            itemList.Add(new Item(itemID, itemName, itemQuantity, itemPrice));

                            OnInventoryUpdated?.Invoke(this, new InventoryUpdatedEventArgs(InventoryAction.Added, itemList[-1], itemList.AsReadOnly(), "Item added"));

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Item successfully added!");
                            Console.ResetColor();
                            Console.ReadLine();
                        }
                        catch (DuplicateItemException e)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(e.Message);
                            Console.ResetColor();
                            Console.ReadLine();
                        }
                        catch (FormatException e)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(e.Message);
                            Console.ResetColor();
                            Console.ReadLine();
                        }
                        break;

                    case "n":
                        end = true;
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice");
                        Console.ResetColor();
                        Console.ReadLine();
                        break;
                }
            }
        }

        public void RemoveItem()
        {
            Console.Clear();
            Console.WriteLine("=== REMOVE ITEM ===");

            try
            {
                Console.WriteLine("Enter the ID of the item you want to remove:");
                int itemID = int.Parse(Console.ReadLine());

                int count = 0;
                for (int i = 0; i < itemList.Count; i++)
                {
                    if (itemID != itemList[i].ItemId)
                    {
                        count++;
                    }
                }

                if (count == itemList.Count)
                {
                    throw new ItemNotFoundException();
                }
                else
                {
                    for (int i = 0; i <= itemList.Count; i++)
                    {
                        if (itemID == itemList[i].ItemId)
                        {
                            Item removedItem = itemList[i];
                            itemList.Remove(itemList[i]);
                            OnInventoryUpdated?.Invoke(this, new InventoryUpdatedEventArgs(InventoryAction.Removed, removedItem,itemList.AsReadOnly(), "Item removed"));
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Item successfully removed!");
                            Console.ResetColor();
                            Console.ReadLine();
                            break;
                        }
                    }
                }
            }
            catch (ItemNotFoundException e)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(e.Message);
                Console.ResetColor();
                Console.ReadLine();
            }
        }

        public void SearchItem()
        {
            Console.Clear();
            Console.WriteLine("=== SEARCH ITEMS ===");

            try
            {
                Console.WriteLine("How do you want to search?");
                foreach (SearchMenu option in Enum.GetValues(typeof(SearchMenu)))
                {
                    Console.WriteLine($"Enter {(int)option} to search for {option.ToString()}");
                }

                int choice = int.Parse(Console.ReadLine());
                IEnumerable<Item> searchItem = null;
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter the id of the item you're searching for:");
                        int id = int.Parse(Console.ReadLine());
                        int count = 0;
                        for (int i = 0; i < itemList.Count; i++)
                        {
                            if (id != itemList[i].ItemId)
                            {
                                count++;
                            }
                        }

                        if (count == itemList.Count)
                        {
                            throw new ItemNotFoundException();
                        }
                        else
                        {
                            searchItem =
                            from item in itemList
                            where item.ItemId == id
                            select item;
                        }
                        break;

                    case 2:
                        Console.WriteLine("Enter the name of the item you're searching for:");
                        string name = Console.ReadLine();
                        int count1 = 0;
                        for (int i = 0; i < itemList.Count; i++)
                        {
                            if (name != itemList[i].Name)
                            {
                                count1++;
                            }
                        }

                        if (count1 == itemList.Count)
                        {
                            throw new ItemNotFoundException();
                        }
                        else
                        {
                            searchItem =
                            from item in itemList
                            where item.Name == name
                            select item;
                        }
                        break;

                    case 3:
                        Console.WriteLine("Choose the range for the quantity of item you're searching for: (</>)");
                        string range = Console.ReadLine();

                        Console.WriteLine("Enter the number to compare to:");
                        int quantity = int.Parse(Console.ReadLine());
                        switch (range)
                        {
                            case ">":
                                searchItem =
                                    from item in itemList
                                    where item.Quantity >= quantity
                                    select item;
                                break;

                            case "<":
                                searchItem =
                                    from item in itemList
                                    where item.Quantity <= quantity
                                    select item;
                                break;

                            default:
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid input");
                                Console.ResetColor();
                                Console.ReadLine();
                                break;
                        }
                        break;

                    case 4:
                        Console.WriteLine("Choose the range for the price of item you're searching for: (</>)");
                        string rangePrice = Console.ReadLine();

                        Console.WriteLine("Enter the price to compare to:");
                        int price = int.Parse(Console.ReadLine());
                        switch (rangePrice)
                        {
                            case ">":
                                searchItem =
                                    from item in itemList
                                    where item.Price >= price
                                    select item;
                                break;

                            case "<":
                                searchItem =
                                    from item in itemList
                                    where item.Price <= price
                                    select item;
                                break;

                            default:
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid input");
                                Console.ResetColor();
                                Console.ReadLine();
                                break;
                        }
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid input");
                        Console.ResetColor();
                        Console.ReadLine();
                        break;
                }

                foreach (Item item in searchItem)
                {
                    Console.WriteLine($"\nID: {item.ItemId}\nName: {item.Name}\nQuantity: {item.Quantity}\nPrice: {item.Price:C}\n");
                }
            }
            catch (ItemNotFoundException e)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(e.Message);
                Console.ResetColor();
                Console.ReadLine();
            }
        }

        public void ViewItems()
        {
            Console.Clear();
            Console.WriteLine("=== VIEW ITEMS ===");

            foreach (Item item in itemList)
            {
                Console.WriteLine($"ID: {item.ItemId}\nName: {item.Name}\nQuantity: {item.Quantity}\nPrice: {item.Price:C}\n");
            }
        }

        public IEnumerable<Item> GetAll()
        {
            return itemList.ToList();
        }

        public void Dispose() { }
    }
}
