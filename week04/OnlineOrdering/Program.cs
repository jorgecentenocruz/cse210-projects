using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 Main Street",
            "Dallas",
            "Texas",
            "USA");

        Customer customer1 = new Customer(
            "John Smith",
            address1);

        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Laptop", "P100", 800, 1));
        order1.AddProduct(new Product("Mouse", "P101", 25, 2));
        order1.AddProduct(new Product("Keyboard", "P102", 50, 1));

        Address address2 = new Address(
            "Colonia Trejo",
            "San Pedro Sula",
            "Cortes",
            "Honduras");

        Customer customer2 = new Customer(
            "Jorge Centeno",
            address2);

        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Coffee", "P200", 10, 3));
        order2.AddProduct(new Product("Mug", "P201", 8, 2));
        order2.AddProduct(new Product("Notebook", "P202", 5, 4));

        Console.WriteLine("ORDER 1");
        Console.WriteLine();

        Console.WriteLine("PACKING LABEL");
        Console.WriteLine(order1.GetPackingLabel());

        Console.WriteLine("SHIPPING LABEL");
        Console.WriteLine(order1.GetShippingLabel());

        Console.WriteLine($"\nTotal Price: ${order1.CalculateTotalCost()}");

        Console.WriteLine("\n----------------------------------\n");

        Console.WriteLine("ORDER 2");
        Console.WriteLine();

        Console.WriteLine("PACKING LABEL");
        Console.WriteLine(order2.GetPackingLabel());

        Console.WriteLine("SHIPPING LABEL");
        Console.WriteLine(order2.GetShippingLabel());

        Console.WriteLine($"\nTotal Price: ${order2.CalculateTotalCost()}");
    }
}