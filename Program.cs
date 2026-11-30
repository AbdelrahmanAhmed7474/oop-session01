
// Question 1
//a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

//DeliveryAddress` is a struct.**Assigning it to another variable copies its values
//  . Changing the copy's `City` or `Street` changes only the copy; the original remains unchanged.

//b) What happens when a Customer variable is copied into another variable and one variable modifies the object?

//b) `Customer` is a class.**Assigning it to another variable copies the reference, not a second `Customer` object.
//    Both variables point to the same object, so changing `Name` through either variable is visible through the other.

// Question 2

//a) a) Identify at least three problems with this design from an encapsulation perspective.?

//1.Any code can write invalid values, such as a blank description or a negative weight.

//2. The struct cannot check or reject invalid changes at the point where data is assigned.

//3. Adding rules later would require finding and updating every place that writes these fields.

//b) b) How can private fields and public properties improve this design ?

//b) Improvement:**keep the backing fields private and expose public properties.

using System;
using System.Globalization;

namespace SmartDeliveryManagement;

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"Building {BuildingNumber}, {Street}, {City}";
    }
}

public struct Shipment
{
    private readonly string _trackingCode;
    private string _description;
    private decimal _weight;
    private decimal _deliveryFee;

    public readonly string TrackingCode => _trackingCode;

    public string Description
    {
        readonly get => _description;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public decimal Weight
    {
        readonly get => _weight;
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        readonly get => _deliveryFee;
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { readonly get; set; }

    public readonly decimal EstimatedCost => DeliveryFee + (Weight * 5m);

    public Shipment(string trackingCode)
        : this(
            trackingCode,
            "Unknown",
            1m,
            50m,
            new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    public Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Tracking code cannot be empty.", nameof(trackingCode));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty.", nameof(description));
        if (weight <= 0)
            throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be greater than zero.");
        if (deliveryFee <= 0)
            throw new ArgumentOutOfRangeException(nameof(deliveryFee), "Delivery fee must be greater than zero.");

        _trackingCode = trackingCode;
        _description = description;
        _weight = weight;
        _deliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;
    }

    public readonly void PrintShipment()
    {
        Console.WriteLine($"Tracking code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight.ToString(CultureInfo.CurrentCulture)} kg");
        Console.WriteLine($"Delivery fee  : {DeliveryFee.ToString("C", CultureInfo.CurrentCulture)}");
        Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated cost: {EstimatedCost.ToString("C", CultureInfo.CurrentCulture)}");
    }
}

public struct DeliveryCenter
{
    private Shipment[]? _shipments;
    private const int Capacity = 10;

    public DeliveryCenter()
    {
        _shipments = new Shipment[Capacity];
    }

    public Shipment this[int index]
    {
        readonly get
        {
            if (_shipments is null || index < 0 || index >= Capacity)
                return default;

            return _shipments[index];
        }
        set
        {
            if (_shipments is not null && index >= 0 && index < Capacity)
                _shipments[index] = value;
        }
    }

    public readonly Shipment this[string trackingCode]
    {
        get
        {
            if (_shipments is null || string.IsNullOrWhiteSpace(trackingCode))
                return default;

            for (int i = 0; i < Capacity; i++)
            {
                if (string.Equals(_shipments[i].TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                    return _shipments[i];
            }

            return default;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (_shipments is null)
            _shipments = new Shipment[Capacity];

        for (int i = 0; i < Capacity; i++)
        {
            if (string.IsNullOrWhiteSpace(_shipments[i].TrackingCode))
            {
                _shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
}

internal static class Program
{
    private static void Main()
    {
        var center = new DeliveryCenter();

        Console.WriteLine("SMART DELIVERY MANAGEMENT SYSTEM");
        Console.WriteLine("Enter information for three shipments.\n");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"--- Shipment {i + 1} ---");
            string trackingCode = ReadRequiredText("Tracking code: ");
            string description = ReadRequiredText("Description: ");
            decimal weight = ReadPositiveDecimal("Weight (kg): ");
            decimal fee = ReadPositiveDecimal("Delivery fee: ");
            string city = ReadRequiredText("Destination city: ");
            string street = ReadRequiredText("Destination street: ");
            int building = ReadNonNegativeInteger("Building number: ");

            var address = new DeliveryAddress(city, street, building);
            var shipment = new Shipment(trackingCode, description, weight, fee, address);

            if (!center.AddShipment(shipment))
                Console.WriteLine("The delivery center is full.");

            Console.WriteLine();
        }

        Console.WriteLine("=== All shipments (integer indexer) ===");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\nShipment at index {i}:");
            center[i].PrintShipment();
        }

        Console.Write("\nEnter a tracking code to search: ");
        string searchCode = Console.ReadLine() ?? string.Empty;
        Shipment result = center[searchCode];

        if (string.IsNullOrEmpty(result.TrackingCode))
        {
            Console.WriteLine("Shipment not found.");
        }
        else
        {
            Console.WriteLine("\nShipment found:");
            result.PrintShipment();
        }

        DemonstrateAddressCopy();
    }

    private static void DemonstrateAddressCopy()
    {
        Console.WriteLine("\n=== DeliveryAddress struct copy ===");
        var original = new DeliveryAddress("Cairo", "Tahrir Street", 12);
        var copy = original;
        copy.City = "Alexandria";
        copy.Street = "Corniche Road";
        copy.BuildingNumber = 25;

        Console.WriteLine($"Original: {original.GetFullAddress()}");
        Console.WriteLine($"Copy    : {copy.GetFullAddress()}");
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();

            Console.WriteLine("Please enter a non-empty value.");
        }
    }

    private static decimal ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? string.Empty;
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value) && value > 0)
                return value;

            Console.WriteLine("Please enter a number greater than zero.");
        }
    }

    private static int ReadNonNegativeInteger(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? string.Empty;
            if (int.TryParse(input, out int value) && value >= 0)
                return value;

            Console.WriteLine("Please enter zero or a positive whole number.");
        }
    }
}






