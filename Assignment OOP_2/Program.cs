using System;

// ============================================================
// Build a Payment System
// A client sent the following requirements. Design and implement the system.
// ============================================================


// ------------------------------------------------------------
// 1) The base type.
// A general PaymentMethod holds a Balance. Outside code can READ it but never
// assign to it - it changes only through operations like charging.
// So the setter is protected: derived cards still need to update it.
//
// 2) The default behaviour.
// Every payment method has: bool Charge(amount).
// By default it deducts the amount and returns false if there is not enough
// money - leaving the balance untouched. Mark it so derived types can replace it.
// ------------------------------------------------------------
public class PaymentMethod
{
    // public getter  -> outside code can read
    // protected setter -> only this class and derived classes can change it
    public decimal Balance { get; protected set; }

    public PaymentMethod(decimal balance)
    {
        Balance = balance;
    }

    // virtual -> derived types can replace (override) this behaviour
    public virtual bool Charge(decimal amount)
    {
        if (amount > Balance)
            return false;          // not enough money, balance untouched

        Balance -= amount;
        return true;
    }
}


// ------------------------------------------------------------
// 3) Debit Card.
// Behaves exactly like the default - the balance can never go below 0.
// Think about whether it needs an override at all.
//
// Answer: NO override needed. The default Charge() already refuses to go below 0,
// so DebitCard just inherits it as-is.
// ------------------------------------------------------------
public class DebitCard : PaymentMethod
{
    public DebitCard(decimal balance) : base(balance)
    {
    }
}


// ------------------------------------------------------------
// 4) Credit Card.
// Has a credit limit, so the balance may go negative - but never past -limit.
// With a limit of 300, a balance of -300 is allowed; -301 is not.
// ------------------------------------------------------------
public class CreditCard : PaymentMethod
{
    public decimal Limit { get; }

    public CreditCard(decimal balance, decimal limit) : base(balance)
    {
        Limit = limit;
    }

    public override bool Charge(decimal amount)
    {
        // balance after charging must stay >= -Limit
        if (Balance - amount < -Limit)
            return false;          // balance untouched

        Balance -= amount;         // allowed because the setter is protected
        return true;
    }
}


public class Program
{
    // ------------------------------------------------------------
    // 5) ProcessPayment.
    // A function that takes ANY payment method and an amount, then charges it -
    // without knowing which type it holds. Adding a new payment type later must
    // not change this function.
    //
    // Answer: take the base type (PaymentMethod) and call the virtual Charge().
    // Polymorphism picks the right version at run time.
    // ------------------------------------------------------------
    public static bool ProcessPayment(PaymentMethod method, decimal amount)
    {
        return method.Charge(amount);
    }

    // ------------------------------------------------------------
    // 6) Test it.
    // A CreditCard with balance 500 and limit 300, charged 700.
    // Then a DebitCard with balance 500, charged 700.
    // Print success or failure and the remaining balance for each.
    // ------------------------------------------------------------
    public static void Main()
    {
        // Credit card: 500 - 700 = -200  (>= -300)  -> success
        PaymentMethod credit = new CreditCard(500, 300);
        bool creditResult = ProcessPayment(credit, 700);
        Console.WriteLine($"CreditCard: {(creditResult ? "Success" : "Failure")}, Remaining Balance = {credit.Balance}");

        // Debit card: 700 > 500 -> failure, balance stays 500
        PaymentMethod debit = new DebitCard(500);
        bool debitResult = ProcessPayment(debit, 700);
        Console.WriteLine($"DebitCard : {(debitResult ? "Success" : "Failure")}, Remaining Balance = {debit.Balance}");
    }

    /* Expected output:
       CreditCard: Success, Remaining Balance = -200
       DebitCard : Failure, Remaining Balance = 500
    */
}