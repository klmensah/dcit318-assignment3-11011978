using System;
using System.Collections.Generic;

//
// ===============================
// DCIT 318 - Assignment 3, Question 1 – Finance Management System
// Requirements covered:
// - records (immutable transaction model)
// - interfaces (processor contract + 3 implementations)
// - sealed classes (SavingsAccount)
// - base/virtual override (Account -> SavingsAccount)
// - data integrity (insufficient funds guard)
// - tracks transactions in FinanceApp
// - Cedi currency output (₵, 2 d.p. formatting)
// ===============================
//

// a) Define core models using records
//    Transaction: Id, Date, Amount, Category
public readonly record struct Transaction(
    int Id,
    DateTime Date,
    decimal Amount,
    string Category
);

// b) Interface for payment/transaction behavior
public interface ITransactionProcessor
{
    void Process(Transaction transaction);
}

// c) Three processors with distinct implementations/messages
public sealed class BankTransferProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"[Bank Transfer] Processed ₵{transaction.Amount:N2} for {transaction.Category}.");
    }
}

public sealed class MobileMoneyProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"[Mobile Money] Processed ₵{transaction.Amount:N2} for {transaction.Category}.");
    }
}

public sealed class CryptoWalletProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"[Crypto Wallet] Processed ₵{transaction.Amount:N2} for {transaction.Category}.");
    }
}

// d) Base Account class
public class Account
{
    public string AccountNumber { get; }
    public decimal Balance { get; protected set; } // protected setter as required

    public Account(string accountNumber, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Account number is required.", nameof(accountNumber));
        if (initialBalance < 0)
            throw new ArgumentOutOfRangeException(nameof(initialBalance), "Initial balance cannot be negative.");

        AccountNumber = accountNumber;
        Balance = initialBalance;
    }

    // virtual: default behavior is to deduct (no guard here by spec)
    public virtual void ApplyTransaction(Transaction transaction)
    {
        Balance -= transaction.Amount;
    }
}

// e) Sealed SavingsAccount with integrity check
public sealed class SavingsAccount : Account
{
    public SavingsAccount(string accountNumber, decimal initialBalance)
        : base(accountNumber, initialBalance) { }

    // If amount > balance => block and display “Insufficient funds”
    // Else apply deduction and print updated balance
    public override void ApplyTransaction(Transaction transaction)
    {
        if (transaction.Amount > Balance)
        {
            Console.WriteLine("Insufficient funds.");
            return;
        }

        Balance -= transaction.Amount;
        Console.WriteLine($"Transaction applied. New balance: ₵{Balance:N2}");
    }
}

// f) FinanceApp orchestrates everything
public sealed class FinanceApp
{
    private readonly List<Transaction> _transactions = new();

    public void Run()
    {
        // i. SavingsAccount with initial balance e.g., 1000
        var account = new SavingsAccount(accountNumber: "ACC-001", initialBalance: 1000m);

        // ii. Three sample transactions (Groceries, Utilities, Entertainment)
        var t1 = new Transaction(Id: 1, Date: DateTime.Now, Amount: 150m, Category: "Groceries");
        var t2 = new Transaction(Id: 2, Date: DateTime.Now, Amount: 300m, Category: "Utilities");
        var t3 = new Transaction(Id: 3, Date: DateTime.Now, Amount: 600m, Category: "Entertainment");

        // iii. Processors per instructions:
        // MobileMoneyProcessor → Transaction 1
        // BankTransferProcessor → Transaction 2
        // CryptoWalletProcessor → Transaction 3
        ITransactionProcessor p1 = new MobileMoneyProcessor();
        ITransactionProcessor p2 = new BankTransferProcessor();
        ITransactionProcessor p3 = new CryptoWalletProcessor();

        p1.Process(t1);  // prints processor message with amount & category
        account.ApplyTransaction(t1); // apply to SavingsAccount (with guard)
        _transactions.Add(t1);

        p2.Process(t2);
        account.ApplyTransaction(t2);
        _transactions.Add(t2);

        p3.Process(t3);
        account.ApplyTransaction(t3);
        _transactions.Add(t3);

        // v. Display all recorded transactions
        Console.WriteLine("\n--- All Transactions Recorded ---");
        foreach (var tx in _transactions)
        {
            Console.WriteLine($"{tx.Id}: {tx.Category} - ₵{tx.Amount:N2} on {tx.Date:g}");
        }

        // Keep the console window open for local testing
        Console.WriteLine("\nPress Enter to exit...");
        Console.ReadLine();
    }
}

// Main(): create FinanceApp and call Run()
public static class Program
{
    public static void Main()
    {
        var app = new FinanceApp();
        app.Run();
    }
}
