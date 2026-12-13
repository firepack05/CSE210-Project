
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Address address1 = new Address(
            "123 Main Street", "Wylie", "Texas", "USA");

        Customer customer1 = new Customer("Kyle Mason", address1);

        Product product1 = new Product("Keyboard", "K101", 45.99, 1);
        Product product2 = new Product("Mouse", "M202", 19.99, 2);

        Order order1 = new Order(customer1);
        order1.AddProduct(product1);
        order1.AddProduct(product2);

        Console.WriteLine("PACKING LABEL");
        Console.WriteLine(order1.GetPackingLabel());

        Console.WriteLine("SHIPPING LABEL");
        Console.WriteLine(order1.GetShippingLabel());

        Console.WriteLine($"Total: ${order1.GetTotal():0.00}");
    }
}
