using System;

class Program
{
    static void Main()
    {
        string[] names = { "Гітара", "Скрипка", "Фортепіано", "Барабани", "Саксофон" };
        decimal[] prices = { 12000m, 15000m, 40000m, 18000m, 25000m };

        decimal total = 0m;

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Магазин музичних інструментів");
        Console.ResetColor();
        Console.WriteLine();

        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Список:");
            Console.ResetColor();

            for (int i = 0; i < names.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"{i + 1}. ");
                Console.ResetColor();
                Console.Write($"{names[i]}  ");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"{prices[i]} грн");
                Console.ResetColor();
            }

            Console.WriteLine("0. Закінчити покупку");
            Console.Write("Вибір: ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 0) break;

            int index = choice - 1;

            Console.Write("Кількість: ");
            int qty = int.Parse(Console.ReadLine());

            total += prices[index] * qty;
        }

        Random rnd = new Random();
        decimal discountPercent = rnd.Next(0, 11);
        decimal discountValue = total * (discountPercent / 100m);
        decimal finalPrice = total - discountValue;

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"Сума без знижки: {total} грн");
        Console.WriteLine($"Знижка: {discountPercent}% = {discountValue} грн");
        Console.WriteLine($"До оплати: {finalPrice} грн");
        Console.ResetColor();

        Console.ReadLine();
    }
}
