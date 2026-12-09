//using System;

//// ============================================================
//// Build a Payment System
//// A client sent the following requirements. Design and implement the system.
//// ============================================================


//// ------------------------------------------------------------
//// 1) The base type.
//// A general PaymentMethod holds a Balance. Outside code can READ it but never
//// assign to it - it changes only through operations like charging.
//// So the setter is protected: derived cards still need to update it.
////
//// 2) The default behaviour.
//// Every payment method has: bool Charge(amount).
//// By default it deducts the amount and returns false if there is not enough
//// money - leaving the balance untouched. Mark it so derived types can replace it.
//// ------------------------------------------------------------
//public class PaymentMethod
//{
//    // public getter  -> outside code can read
//    // protected setter -> only this class and derived classes can change it
//    public decimal Balance { get; protected set; }

//    public PaymentMethod(decimal balance)
//    {
//        Balance = balance;
//    }

//    // virtual -> derived types can replace (override) this behaviour
//    public virtual bool Charge(decimal amount)
//    {
//        if (amount > Balance)
//            return false;          // not enough money, balance untouched

//        Balance -= amount;
//        return true;
//    }
//}


//// ------------------------------------------------------------
//// 3) Debit Card.
//// Behaves exactly like the default - the balance can never go below 0.
//// Think about whether it needs an override at all.
////
//// Answer: NO override needed. The default Charge() already refuses to go below 0,
//// so DebitCard just inherits it as-is.
//// ------------------------------------------------------------
//public class DebitCard : PaymentMethod
//{
//    public DebitCard(decimal balance) : base(balance)
//    {
//    }
//}


//// ------------------------------------------------------------
//// 4) Credit Card.
//// Has a credit limit, so the balance may go negative - but never past -limit.
//// With a limit of 300, a balance of -300 is allowed; -301 is not.
//// ------------------------------------------------------------
//public class CreditCard : PaymentMethod
//{
//    public decimal Limit { get; }

//    public CreditCard(decimal balance, decimal limit) : base(balance)
//    {
//        Limit = limit;
//    }

//    public override bool Charge(decimal amount)
//    {
//        // balance after charging must stay >= -Limit
//        if (Balance - amount < -Limit)
//            return false;          // balance untouched

//        Balance -= amount;         // allowed because the setter is protected
//        return true;
//    }
//}


//public class Program
//{
//    // ------------------------------------------------------------
//    // 5) ProcessPayment.
//    // A function that takes ANY payment method and an amount, then charges it -
//    // without knowing which type it holds. Adding a new payment type later must
//    // not change this function.
//    //
//    // Answer: take the base type (PaymentMethod) and call the virtual Charge().
//    // Polymorphism picks the right version at run time.
//    // ------------------------------------------------------------
//    public static bool ProcessPayment(PaymentMethod method, decimal amount)
//    {
//        return method.Charge(amount);
//    }

//    // ------------------------------------------------------------
//    // 6) Test it.
//    // A CreditCard with balance 500 and limit 300, charged 700.
//    // Then a DebitCard with balance 500, charged 700.
//    // Print success or failure and the remaining balance for each.
//    // ------------------------------------------------------------
//    public static void Main()
//    {
//        // Credit card: 500 - 700 = -200  (>= -300)  -> success
//        PaymentMethod credit = new CreditCard(500, 300);
//        bool creditResult = ProcessPayment(credit, 700);
//        Console.WriteLine($"CreditCard: {(creditResult ? "Success" : "Failure")}, Remaining Balance = {credit.Balance}");

//        // Debit card: 700 > 500 -> failure, balance stays 500
//        PaymentMethod debit = new DebitCard(500);
//        bool debitResult = ProcessPayment(debit, 700);
//        Console.WriteLine($"DebitCard : {(debitResult ? "Success" : "Failure")}, Remaining Balance = {debit.Balance}");
//    }

//    /* Expected output:
//       CreditCard: Success, Remaining Balance = -200
//       DebitCard : Failure, Remaining Balance = 500
//    */
//}



using System;

// ============================================================
// C# OOP Assignment
// OOP 02 - Smart Delivery Management System
// Part 02 : Practical
// ============================================================
// NOTE: Assignment 01 was not attached, so the Assignment 01 parts (validation
// rules, constructor overloading, indexers, AddShipment) are rebuilt from the
// description in this assignment. Adjust the validation rules if yours differ.


// ------------------------------------------------------------
// Before You Start
// - Convert Shipment into a class.
// - Convert DeliveryCenter into a class.
// - Keep DeliveryAddress as a struct, since it represents a value object.
// ------------------------------------------------------------
public struct DeliveryAddress
{
    public string Street { get; }
    public string City { get; }

    public DeliveryAddress(string street, string city)
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street cannot be empty.");
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be empty.");

        Street = street.Trim();
        City = city.Trim();
    }

    public override string ToString() => $"{Street}, {City}";
}


// ------------------------------------------------------------
// 1. Shipment Class
// Reuse your Shipment class from Assignment 01.
// Properties: TrackingCode (string), Description (string), Weight (decimal),
//             DeliveryFee (decimal), Destination (DeliveryAddress)
// Keep all validation rules from Assignment 01.
// The class should also keep:
//   - Constructor Overloading
//   - EstimatedCost property
//   - UpdateDeliveryFee()
//   - PrintShipment()
// ------------------------------------------------------------
public class Shipment
{
    private string _trackingCode = "";
    private string _description = "";
    private decimal _weight;
    private decimal _deliveryFee;

    public string TrackingCode
    {
        get => _trackingCode;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tracking code cannot be null, empty, or whitespace.");
            _trackingCode = value.Trim();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Description cannot be null, empty, or whitespace.");
            _description = value.Trim();
        }
    }

    public decimal Weight
    {
        get => _weight;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Weight must be greater than 0.");
            _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get => _deliveryFee;
        set
        {
            if (value < 0)
                throw new ArgumentException("Delivery fee cannot be negative.");
            _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    // ----- Constructor Overloading -----

    // 1) Default values
    public Shipment() : this("N/A", "No description", 1, 0, new DeliveryAddress("N/A", "N/A"))
    {
    }

    // 2) Without delivery fee (fee = 0) - chains to the full constructor
    public Shipment(string trackingCode, string description, decimal weight, DeliveryAddress destination)
        : this(trackingCode, description, weight, 0, destination)
    {
    }

    // 3) Full constructor
    public Shipment(string trackingCode, string description, decimal weight,
                    decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    // virtual -> derived shipment types can replace the formula
    public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);

    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;   // validation happens inside the property
    }

    // ----- Printing (template: same layout, derived types plug in their parts) -----
    protected virtual string ShipmentType => "Shipment";
    protected virtual int LabelWidth => 14;
    protected virtual void PrintExtraDetails() { }

    protected void PrintLine(string label, string value)
    {
        Console.WriteLine($"{label.PadRight(LabelWidth)}: {value}");
    }

    public void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        PrintLine("Tracking Code", TrackingCode);
        PrintLine("Description", Description);
        PrintLine("Weight", $"{Weight} KG");
        PrintLine("Delivery Fee", $"{DeliveryFee} EGP");
        PrintExtraDetails();
        PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
    }
}


// ------------------------------------------------------------
// 2. Create Three Shipment Types
//
// StandardShipment
// Create a class named StandardShipment that inherits from Shipment.
// This class does not contain any additional properties.
// Create a constructor that initializes all inherited members using
// constructor chaining.
// ------------------------------------------------------------
public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight,
                            decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    protected override string ShipmentType => "Standard Shipment";
}


// ------------------------------------------------------------
// ExpressShipment
// Create a class named ExpressShipment that inherits from Shipment.
// Add the property: ExtraFee (decimal)
// Requirements:
//   - ExtraFee must be greater than or equal to 0.
//   - Override the EstimatedCost property to include the extra fee.
// Formula: DeliveryFee + (Weight x 5) + ExtraFee
// Create a constructor that initializes all inherited members and ExtraFee.
// ------------------------------------------------------------
public class ExpressShipment : Shipment
{
    private decimal _extraFee;

    public decimal ExtraFee
    {
        get => _extraFee;
        set
        {
            if (value < 0)
                throw new ArgumentException("Extra fee cannot be negative.");
            _extraFee = value;
        }
    }

    public ExpressShipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    // DeliveryFee + (Weight * 5) + ExtraFee
    public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

    protected override string ShipmentType => "Express Shipment";

    protected override void PrintExtraDetails()
    {
        PrintLine("Extra Fee", $"{ExtraFee} EGP");
    }
}


// ------------------------------------------------------------
// InternationalShipment
// Create a class named InternationalShipment that inherits from Shipment.
// Add the properties: DestinationCountry (string), CustomsFee (decimal)
// Requirements:
//   - DestinationCountry cannot be null, empty, or whitespace.
//   - CustomsFee must be greater than or equal to 0.
//   - Override the EstimatedCost property to include the customs fee.
// Formula: DeliveryFee + (Weight x 5) + CustomsFee
// Create a constructor that initializes all inherited members and the new
// properties.
// ------------------------------------------------------------
public class InternationalShipment : Shipment
{
    private string _destinationCountry = "";
    private decimal _customsFee;

    public string DestinationCountry
    {
        get => _destinationCountry;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Destination country cannot be null, empty, or whitespace.");
            _destinationCountry = value.Trim();
        }
    }

    public decimal CustomsFee
    {
        get => _customsFee;
        set
        {
            if (value < 0)
                throw new ArgumentException("Customs fee cannot be negative.");
            _customsFee = value;
        }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination,
                                 string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    // DeliveryFee + (Weight * 5) + CustomsFee
    public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

    protected override string ShipmentType => "International Shipment";
    protected override int LabelWidth => 20;

    protected override void PrintExtraDetails()
    {
        PrintLine("Destination Country", DestinationCountry);
        PrintLine("Customs Fee", $"{CustomsFee} EGP");
    }
}


// ------------------------------------------------------------
// 3. DeliveryCenter Class
// Extend your DeliveryCenter class.
// Members: CenterName (string), Shipments (Shipment[])
// Requirements:
//   - The center can store up to 20 shipments.
//   - The Shipment array must be private.
//   - Keep the indexers from Assignment 01.
//   - Keep the AddShipment() method from Assignment 01.
// ------------------------------------------------------------
public class DeliveryCenter
{
    private const int MaxShipments = 20;

    private readonly Shipment[] _shipments = new Shipment[MaxShipments];  // private array
    private int _count;
    private string _centerName = "";

    public string CenterName
    {
        get => _centerName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Center name cannot be null, empty, or whitespace.");
            _centerName = value.Trim();
        }
    }

    public int Count => _count;

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    // Indexer 1: by position
    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException("Invalid shipment index.");
            return _shipments[index];
        }
    }

    // Indexer 2: by tracking code (returns null if not found)
    public Shipment? this[string trackingCode]
    {
        get
        {
            int index = FindIndex(trackingCode);
            return index >= 0 ? _shipments[index] : null;
        }
    }

    private int FindIndex(string trackingCode)
    {
        for (int i = 0; i < _count; i++)
        {
            if (string.Equals(_shipments[i].TrackingCode, trackingCode?.Trim(),
                              StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return -1;
    }

    // Kept from Assignment 01: returns false if the center is full or the code already exists
    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null || _count >= MaxShipments)
            return false;

        if (FindIndex(shipment.TrackingCode) >= 0)
            return false;

        _shipments[_count] = shipment;
        _count++;
        return true;
    }

    // --------------------------------------------------------
    // RemoveShipment
    // Searches for a shipment using its tracking code.
    // If found: remove the shipment and return true.
    // Otherwise: return false.
    // --------------------------------------------------------
    public bool RemoveShipment(string trackingCode)
    {
        int index = FindIndex(trackingCode);
        if (index < 0)
            return false;

        // shift everything after the removed item one step to the left
        for (int i = index; i < _count - 1; i++)
            _shipments[i] = _shipments[i + 1];

        _count--;
        _shipments[_count] = null!;   // clear the last (now duplicate) slot
        return true;
    }

    // --------------------------------------------------------
    // PrintAllShipments
    // void PrintAllShipments()
    // Print all stored shipments.
    // --------------------------------------------------------
    public void PrintAllShipments()
    {
        if (_count == 0)
        {
            Console.WriteLine("No shipments found.");
            return;
        }

        for (int i = 0; i < _count; i++)
        {
            _shipments[i].PrintShipment();   // polymorphism: each type prints itself
            Console.WriteLine();
            Console.WriteLine(new string('-', 40));
            Console.WriteLine();
        }
    }
}


// ------------------------------------------------------------
// 4. Demonstrate Class Relationships
// Inheritance:
//   Shipment
//   |-- StandardShipment
//   |-- ExpressShipment
//   `-- InternationalShipment
// (shown above: every shipment type inherits from Shipment, and
//  DeliveryCenter stores them all in a single Shipment[] array)
// ------------------------------------------------------------


// ------------------------------------------------------------
// 5. In Main
// Build a Console Application that performs the following:
//  1. Create a DeliveryCenter.
//  2. Read the center name from the user.
//  3. Create one StandardShipment.
//  4. Create one ExpressShipment.
//  5. Create one InternationalShipment.
//  6. Read all shipment data from the user.
//  7. Add the shipments to the delivery center.
//  8. Print all shipments.
//  9. Search for a shipment using the existing tracking code indexer.
// 10. Remove one shipment using its tracking code.
// 11. Print the remaining shipments.
// ------------------------------------------------------------
public class Program
{
    // ----- input helpers -----
    static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();
            Console.WriteLine("Value cannot be empty.");
        }
    }

    static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value))
                return value;
            Console.WriteLine("Please enter a valid number.");
        }
    }

    static DeliveryAddress ReadAddress()
    {
        string street = ReadText("Street: ");
        string city = ReadText("City: ");
        return new DeliveryAddress(street, city);
    }

    // Re-asks for the data if any validation rule throws
    static T ReadUntilValid<T>(Func<T> create) where T : class
    {
        while (true)
        {
            try
            {
                return create();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid data: {ex.Message} Please try again.\n");
            }
        }
    }

    public static void Main()
    {
        // 1 + 2) Create a DeliveryCenter and read its name
        Console.WriteLine("Enter Delivery Center Name:");
        DeliveryCenter center = ReadUntilValid(() => new DeliveryCenter(ReadText("")));
        Console.WriteLine();

        // 3 + 6) StandardShipment
        Console.WriteLine("--- Standard Shipment ---");
        StandardShipment standard = ReadUntilValid(() => new StandardShipment(
            ReadText("Tracking Code: "),
            ReadText("Description: "),
            ReadDecimal("Weight (KG): "),
            ReadDecimal("Delivery Fee (EGP): "),
            ReadAddress()));
        Console.WriteLine();

        // 4 + 6) ExpressShipment
        Console.WriteLine("--- Express Shipment ---");
        ExpressShipment express = ReadUntilValid(() => new ExpressShipment(
            ReadText("Tracking Code: "),
            ReadText("Description: "),
            ReadDecimal("Weight (KG): "),
            ReadDecimal("Delivery Fee (EGP): "),
            ReadAddress(),
            ReadDecimal("Extra Fee (EGP): ")));
        Console.WriteLine();

        // 5 + 6) InternationalShipment
        Console.WriteLine("--- International Shipment ---");
        InternationalShipment international = ReadUntilValid(() => new InternationalShipment(
            ReadText("Tracking Code: "),
            ReadText("Description: "),
            ReadDecimal("Weight (KG): "),
            ReadDecimal("Delivery Fee (EGP): "),
            ReadAddress(),
            ReadText("Destination Country: "),
            ReadDecimal("Customs Fee (EGP): ")));
        Console.WriteLine();

        // 7) Add the shipments to the delivery center
        Shipment[] all = { standard, express, international };
        foreach (Shipment s in all)
        {
            if (center.AddShipment(s))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine($"Could not add shipment {s.TrackingCode} (center full or duplicate code).");
        }
        Console.WriteLine();

        // 8) Print all shipments
        Console.WriteLine(new string('=', 40));
        Console.WriteLine($"Delivery Center : {center.CenterName}");
        Console.WriteLine(new string('=', 40));
        center.PrintAllShipments();

        // 9) Search using the tracking code indexer
        Console.WriteLine("Enter Tracking Code to Search:");
        string searchCode = ReadText("");
        Shipment? found = center[searchCode];
        Console.WriteLine();
        if (found != null)
            found.PrintShipment();
        else
            Console.WriteLine("Shipment not found.");
        Console.WriteLine();

        // 10) Remove one shipment using its tracking code
        Console.WriteLine("Enter Tracking Code to Remove:");
        string removeCode = ReadText("");
        Console.WriteLine();
        Console.WriteLine(center.RemoveShipment(removeCode)
            ? "Shipment Removed Successfully."
            : "Shipment not found.");
        Console.WriteLine();

        // 11) Print the remaining shipments
        Console.WriteLine(new string('=', 40));
        Console.WriteLine("Remaining Shipments");
        Console.WriteLine(new string('=', 40));
        center.PrintAllShipments();
    }
}