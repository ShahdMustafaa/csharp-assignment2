using System;

class Program
{
    static void Main()
    {
        int pages = 464;
        if (pages > 300)
        {
            Console.WriteLine("Long Book");
        }
        else
        {
            Console.WriteLine("Short Book");
        }
        bool isAvailable = true;
        if (pages > 300 && isAvailable)
        {
            Console.WriteLine("You can borrow this book");
        }
        string title = "Refactoring";

        switch (title)
        {
            case "Clean Code":
                Console.WriteLine("Clean software practices");
                break;
            case "Refactoring":
                Console.WriteLine("Improving code structure");
                break;
            default:
                Console.WriteLine("Other book");
                break;
        }
        string sizaLbel = (pages > 300) ? "Long Book" : "Short Book";
        Console.WriteLine(sizaLbel);
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine(i);
        }
        int count = 1;
        while (count <= 3)
        {
            Console.WriteLine("Reading pages" + count);
            count++;
        }
        for (int i = 1; i <= 6; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i + " is Even");
            }
            else
            {
                Console.WriteLine(i + " is Odd");
            }
        }
        string[] books = { "Clean Code", "Refactoring", "The Pragmatic Orogrammer" };

        foreach (string book in books)
        {
            Console.WriteLine("Book: " + book);
        }
        int[] prices = { 50, 120, 80 };
        int sum = 0;
        foreach (int price in prices)
        {
            sum += price;
        }
        Console.WriteLine("Total: " + sum);
        int result = AddNumbers(15, 25);
        Console.WriteLine("Result: " + result);
        PrintBookInfo("Clean Code");
    }
    static int AddNumbers(int a, int b)
    {
        return a + b;
    }
    static void PrintBookInfo(string bookTitle)
    {
        Console.WriteLine("Selcted book: " + bookTitle);
    }

}

