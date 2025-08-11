using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY2
{
    
        class Item
        {
            public string Code;
            public string Name;
            public double UnitPrice;
            public int CurrentStock;
            public int MinStock;
            public int[] Last7DaysSales = new int[7];
            public int LeadTimeDays;

            public Item(string code, string name, double price, int currentStock, int minStock, int[] sales, int leadTime)
            {
                Code = code;
                Name = name;
                UnitPrice = price;
                CurrentStock = currentStock;
                MinStock = minStock;
                Last7DaysSales = sales;
                LeadTimeDays = leadTime;
            }

            public double AverageDailySales()
            {
                double total = 0;
                for (int i = 0; i < Last7DaysSales.Length; i++)
                {
                    total += Last7DaysSales[i];
                }
                return total / 7;
            }

            public bool NeedsReorder()
            {
                double projectedUsage = AverageDailySales() * LeadTimeDays;
                return CurrentStock <= projectedUsage || CurrentStock <= MinStock;
            }

            public double UrgencyScore()
            {
                return (AverageDailySales() * LeadTimeDays) - CurrentStock;
            }
        }

        internal class Program
        {
            static void Main(string[] args)
            {
                Console.Write("Enter number of items: ");
                int itemCount = int.Parse(Console.ReadLine());

                Item[] inventory = new Item[itemCount];

                for (int i = 0; i < itemCount; i++)
                {
                    Console.WriteLine("\n Enter details for Item " + (i + 1) + " ");

                    Console.Write("Code: ");
                    string code = Console.ReadLine();

                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    double price;
                    while (true)
                    {
                        Console.Write("Unit Price: ");
                        if (double.TryParse(Console.ReadLine(), out price) && price > 0)
                            break;
                        Console.WriteLine("Invalid! Price must be positive.");
                    }

                    int currentStock;
                    while (true)
                    {
                        Console.Write("Current Stock: ");
                        if (int.TryParse(Console.ReadLine(), out currentStock) && currentStock >= 0)
                            break;
                        Console.WriteLine("Invalid! Stock cannot be negative.");
                    }

                    int minStock;
                    while (true)
                    {
                        Console.Write("Min Stock: ");
                        if (int.TryParse(Console.ReadLine(), out minStock) && minStock >= 0)
                            break;
                        Console.WriteLine("Invalid! Min stock cannot be negative.");
                    }

                    int[] sales = new int[7];
                    Console.WriteLine("Enter sales for the last 7 days:");
                    for (int d = 0; d < 7; d++)
                    {
                        while (true)
                        {
                            Console.Write("Day " + (d + 1) + ": ");
                            if (int.TryParse(Console.ReadLine(), out sales[d]) && sales[d] >= 0)
                                break;
                            Console.WriteLine("Invalid! Sales cannot be negative.");
                        }
                    }

                    int leadTime;
                    while (true)
                    {
                        Console.Write("Lead Time (days): ");
                        if (int.TryParse(Console.ReadLine(), out leadTime) && leadTime > 0)
                            break;
                        Console.WriteLine("Invalid! Lead time must be positive.");
                    }

                    inventory[i] = new Item(code, name, price, currentStock, minStock, sales, leadTime);
                }

                for (int i = 0; i < inventory.Length - 1; i++)
                {
                    for (int j = 0; j < inventory.Length - i - 1; j++)
                    {
                        if (inventory[j].UrgencyScore() < inventory[j + 1].UrgencyScore())
                        {
                            Item temp = inventory[j];
                            inventory[j] = inventory[j + 1];
                            inventory[j + 1] = temp;
                        }
                    }
                }

                Console.WriteLine("\n=== REORDER LIST ===");
                bool found = false;
                for (int i = 0; i < inventory.Length; i++)
                {
                    if (inventory[i].NeedsReorder())
                    {
                        found = true;
                        Console.WriteLine(inventory[i].Code + " - " + inventory[i].Name +
                                          "  Urgency: " + inventory[i].UrgencyScore().ToString("F2") +
                                          "  Stock: " + inventory[i].CurrentStock +
                                          "  Avg Daily Sales: " + inventory[i].AverageDailySales().ToString("F2"));
                    }
                }

                if (!found)
                {
                    Console.WriteLine("No items need reordering.");
                }
            }
        }
    
}
    