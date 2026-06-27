internal class Program
{
    private static void Main(string[] args)
    {


        /* Write a C# console application that simulates a simple product inventory system.

             The program should:

                 Ask the user to enter 10 product names and store them in a string array.

                 Ask the user to enter the price of each product and store them in a double array.

                 Use a loop to take all inputs from the user.

             After input is completed:

                 Display all products with their prices in a formatted list.

                 Ask the user to enter a price limit.

             Using a loop:

                 Display only the products that have a price less than or equal to the entered limit.

             If no products match the condition, display:

                 "No products found under this price limit." */


        string[] productNames = new string[10];
        double[] productPrices = new double[10];

        for (int i = 0; i < productNames.Length; i++)
        {
            Console.Write($"Enter the product number {i + 1} name: ");
            productNames[i] = Console.ReadLine();

        }

        Console.WriteLine("\n====================\n");

        for (int i = 0; i < productPrices.Length; i++)
        {
            Console.Write($"Enter the product number {i + 1} price: ");
            productPrices[i] = double.Parse(Console.ReadLine());
        }

        Console.WriteLine("\n====================\n");

        for (int i = 0; i < productNames.Length; i++)
        {
            Console.WriteLine($"Product: {productNames[i]}, Price: {productPrices[i]:C}");
        }

        Console.WriteLine("\n====================\n");

        Console.Write("Enter your price limit: ");
        double priceLimit = double.Parse(Console.ReadLine());

        Console.WriteLine("\n====================\n");

        bool matchFound = false;

        for (int i = 0; i < productNames.Length; i++)
        {
            if (productPrices[i] <= priceLimit)
            {
                Console.WriteLine($"Product: {productNames[i]}, Price: {productPrices[i]:C}");
                matchFound = true;
            }

        }

        if (matchFound == false)
        {
            Console.WriteLine("No products found under this price limit.");
        }


    }
}