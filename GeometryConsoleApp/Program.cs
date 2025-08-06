using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.FeatureManagement;
using Shapes;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class Program
{
    public static async Task Main(string[] args)
    {
        // Step 2: Setup Feature Management
        var featureManagement = new Dictionary<string, string>
        {
            { "FeatureManagement:Square", "true" },
            { "FeatureManagement:Rectangle", "false" },
            { "FeatureManagement:Triangle", "true" }
        };

        IConfigurationRoot configuration = new ConfigurationBuilder().AddInMemoryCollection(featureManagement).Build();

        // Step 3: Setup Dependency Injection
        var services = new ServiceCollection();
        services.AddFeatureManagement(configuration);
        var serviceProvider = services.BuildServiceProvider();

        // The rest of the application logic will go here...
        // Step 4: Control Access to Shapes
        var featureManager = serviceProvider.GetRequiredService<IFeatureManager>();

        Console.WriteLine("Welcome to the Geometry Application!");
        Console.WriteLine("Available shapes:");

        if (await featureManager.IsEnabledAsync("Square")) Console.WriteLine("- Square (s)");
        if (await featureManager.IsEnabledAsync("Rectangle")) Console.WriteLine("- Rectangle (r)");
        if (await featureManager.IsEnabledAsync("Triangle")) Console.WriteLine("- Triangle (t)");

        // Step 5: Accept User Input
        Console.Write("\nChoose a shape letter: ");
        string choice = Console.ReadLine()?.ToLower();

        IShape shape = null;

        if (choice == "s" && await featureManager.IsEnabledAsync("Square"))
        {
            Console.Write("Enter the side length for the square: ");
            double side = Convert.ToDouble(Console.ReadLine());
            shape = new Square(side);
        }
        else if (choice == "r" && await featureManager.IsEnabledAsync("Rectangle"))
        {
            Console.Write("Enter the length for the rectangle: ");
            double length = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter the width for the rectangle: ");
            double width = Convert.ToDouble(Console.ReadLine());
            shape = new Rectangle(length, width);
        }
        else if (choice == "t" && await featureManager.IsEnabledAsync("Triangle"))
        {
            Console.Write("Enter side A for perimeter: ");
            double sideA = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter side B for perimeter: ");
            double sideB = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter side C for perimeter: ");
            double sideC = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter the base for area: ");
            double tBase = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter the height for area: ");
            double tHeight = Convert.ToDouble(Console.ReadLine());
            shape = new Triangle(sideA, sideB, sideC, tBase, tHeight);
        }
        else
        {
            Console.WriteLine("Invalid choice or feature is disabled.");
        }

        if (shape != null)
        {
            Console.WriteLine($"\n--- Results ---");
            Console.WriteLine($"Area: {shape.CalculateArea()}");
            Console.WriteLine($"Perimeter: {shape.CalculatePerimeter()}");
        }
    }
}