
using System;
using System.Collections.Generic;

class BankAccount
{
    // Instance Variables
    public long accountNumber;
    public string accountHolderName = "";
    public decimal balance;
    public string accountType = "";
    public int age;
    public char gender;
    public bool isActive;

    // Static Variables
    public static string bankName = "ABC Bank";
    public static int totalAccounts = 0;
    public static int totalTransactions = 0;

    // Constant Fields
    public const decimal MINIMUM_BALANCE = 500;
    public const decimal MAXIMUM_WITHDRAWAL = 25000;

    // Readonly Field
    public readonly DateTime accountCreatedDate = DateTime.Now;

    // PIN
    public string accountPin = "";

    // Transaction History
    public List<Transaction> transactions = new List<Transaction>();

    // Create Account
    public void CreateAccount()
    {
        Console.WriteLine("\n========== CREATE BANK ACCOUNT ==========");

        Console.Write("Enter Account Number: ");
        long number;

        while (!long.TryParse(Console.ReadLine(), out number) ||
               !ValidateAccountNumber(number))
        {
            Console.Write("Invalid account number. Enter again: ");
        }

        accountNumber = number;

        Console.Write("Enter Account Holder Name: ");
        accountHolderName = Console.ReadLine() ?? "";

        while (string.IsNullOrWhiteSpace(accountHolderName))
        {
            Console.Write("Name cannot be empty. Enter again: ");
            accountHolderName = Console.ReadLine() ?? "";
        }

        Console.Write("Enter Age: ");

        while (!int.TryParse(Console.ReadLine(), out age) || age <= 0)
        {
            Console.Write("Enter a valid age: ");
        }

        Console.Write("Enter Gender (M/F): ");

        int genderInput = Console.Read();

        if (genderInput == -1)
        {
            gender = 'U';
        }
        else
        {
            gender = char.ToUpper((char)genderInput);
        }

        Console.WriteLine("Character integer value: " + genderInput);
        Console.ReadLine();

        Console.WriteLine("\nSelect Account Type:");
        Console.WriteLine("1. Savings Account");
        Console.WriteLine("2. Current Account");
        Console.WriteLine("3. Salary Account");

        int choice;

        while (!int.TryParse(Console.ReadLine(), out choice) ||
               choice < 1 || choice > 3)
        {
            Console.Write("Invalid choice. Enter 1, 2 or 3: ");
        }

        switch (choice)
        {
            case 1:
                accountType = "Savings";
                break;

            case 2:
                accountType = "Current";
                break;

            case 3:
                accountType = "Salary";
                break;
        }

        Console.Write("Enter Initial Deposit Amount: ");

        decimal initialDeposit;

        while (!decimal.TryParse(Console.ReadLine(), out initialDeposit) ||
               initialDeposit < MINIMUM_BALANCE)
        {
            Console.Write("Minimum initial deposit is Rs. 500. Enter again: ");
        }

        balance = initialDeposit;

        Console.Write("Create a 4-digit Account PIN: ");
        accountPin = Console.ReadLine() ?? "";

        while (accountPin.Length != 4 ||
               !int.TryParse(accountPin, out _))
        {
            Console.Write("Enter a valid 4-digit PIN: ");
            accountPin = Console.ReadLine() ?? "";
        }

        isActive = true;
        totalAccounts++;

        // Record Initial Deposit After Successful Account Creation
        totalTransactions++;

        transactions.Add(new Transaction(
            totalTransactions,
            "Initial Deposit",
            initialDeposit,
            balance));

        Console.WriteLine("\nAccount Created Successfully!");
        Console.WriteLine("Account Number: " + accountNumber);
        Console.WriteLine("Account Holder: " + accountHolderName);
        Console.WriteLine("Account Type: " + accountType);
        Console.WriteLine("Balance: Rs. " + balance);
    }

    // Validate Account Number
    public static bool ValidateAccountNumber(long number)
    {
        return number >= 100000000000 &&
               number <= 999999999999;
    }

    // Display Bank Name
    public static void DisplayBankName()
    {
        Console.WriteLine("Bank Name: " + bankName);
    }

    // Display Bank Statistics
    public static void DisplayBankStatistics()
    {
        Console.WriteLine("\n========== BANK STATISTICS ==========");
        Console.WriteLine("Bank Name: " + bankName);
        Console.WriteLine("Total Accounts: " + totalAccounts);
        Console.WriteLine("Total Transactions: " + totalTransactions);
    }

    // Display Banking Menu
    public static void DisplayMenu()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("       BANKING MANAGEMENT SYSTEM");
        Console.WriteLine("========================================");

        Console.WriteLine("1. Create Bank Account");
        Console.WriteLine("2. Deposit Amount");
        Console.WriteLine("3. Withdraw Amount");
        Console.WriteLine("4. Check Balance");
        Console.WriteLine("5. Display Account Details");
        Console.WriteLine("6. Display Transaction History");
        Console.WriteLine("7. Calculate Interest");
        Console.WriteLine("8. Transfer Amount");
        Console.WriteLine("9. Display Bank Statistics");
        Console.WriteLine("10. Exit");

        Console.Write("\nEnter your choice: ");
    }

    // Deposit
    public void Deposit(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive. Deposit denied.");
            return;
        }

        if (amount > 0)
        {
            decimal previousBalance = balance;

            balance = balance + amount;
            totalTransactions++;

            transactions.Add(new Transaction(
                totalTransactions,
                "Deposit",
                amount,
                balance));

            Console.WriteLine("\n========== TRANSACTION DETAILS ==========");
            Console.WriteLine("Transaction Type: Deposit");
            Console.WriteLine("Deposit Amount: Rs. " + amount);
            Console.WriteLine("Previous Balance: Rs. " + previousBalance);
            Console.WriteLine("Updated Balance: Rs. " + balance);
            Console.WriteLine("\nTransaction Completed Successfully!");
        }
        else
        {
            Console.WriteLine("Error: Deposit amount must be greater than zero.");
        }
    }

    // Withdraw
    public void Withdraw(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive. Withdrawal denied.");
        }
        else
        {
            if (amount > 0)
            {
                if (amount <= MAXIMUM_WITHDRAWAL)
                {
                    if (amount <= balance)
                    {
                        if (balance - amount >= MINIMUM_BALANCE)
                        {
                            decimal previousBalance = balance;

                            balance = balance - amount;
                            totalTransactions++;

                            transactions.Add(new Transaction(
                                totalTransactions,
                                "Withdrawal",
                                amount,
                                balance));

                            Console.WriteLine("\n========== TRANSACTION DETAILS ==========");
                            Console.WriteLine("Transaction Type: Withdrawal");
                            Console.WriteLine("Withdrawal Amount: Rs. " + amount);
                            Console.WriteLine("Previous Balance: Rs. " + previousBalance);
                            Console.WriteLine("Remaining Balance: Rs. " + balance);
                            Console.WriteLine("\nWithdrawal Successful!");
                        }
                        else
                        {
                            Console.WriteLine("Minimum balance of Rs. 500 must be maintained.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Insufficient balance.");
                    }
                }
                else
                {
                    Console.WriteLine("Maximum withdrawal limit is Rs. 25000.");
                }
            }
            else
            {
                Console.WriteLine("Withdrawal amount must be greater than zero.");
            }
        }
    }

    // Check Balance
    public decimal CheckBalance()
    {
        Console.WriteLine("\nCurrent Account Balance: Rs. " + balance);
        return balance;
    }

    // Get Customer Category
    public string GetCustomerCategory()
    {
        string category;

        if (balance >= 100000)
        {
            category = "Platinum";
        }
        else if (balance >= 50000)
        {
            category = "Gold";
        }
        else if (balance >= 10000)
        {
            category = "Silver";
        }
        else
        {
            category = "Regular";
        }

        return category;
    }

    // Display Account Details
    public void DisplayAccountDetails()
    {
        Console.WriteLine("\n========== ACCOUNT DETAILS ==========");
        Console.WriteLine("Bank Name: " + bankName);
        Console.WriteLine("Account Number: " + accountNumber);
        Console.WriteLine("Account Holder: " + accountHolderName);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Gender: " + gender);
        Console.WriteLine("Account Type: " + accountType);
        Console.WriteLine("Balance: Rs. " + balance);
        Console.WriteLine("Customer Category: " + GetCustomerCategory());
        Console.WriteLine("Account Active: " + isActive);
        Console.WriteLine("Account Created Date: " + accountCreatedDate);
    }

    // Display Transactions
    public void DisplayTransactions()
    {
        Console.WriteLine("\n========== TRANSACTION HISTORY ==========");

        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions available.");
        }
        else
        {
            foreach (Transaction transaction in transactions)
            {
                Console.WriteLine("\nTransaction ID: " + transaction.transactionId);
                Console.WriteLine("Transaction Type: " + transaction.transactionType);
                Console.WriteLine("Amount: Rs. " + transaction.transactionAmount);
                Console.WriteLine("Date: " + transaction.transactionDate);
                Console.WriteLine("Remaining Balance: Rs. " + transaction.remainingBalance);
            }
        }
    }

    // Calculate Interest
    public void CalculateInterest()
    {
        decimal interestRate = accountType switch
        {
            "Savings" => 4.0m,
            "Current" => 0.0m,
            "Salary" => 3.5m,
            _ => 0.0m
        };

        decimal amount = balance;

        Console.WriteLine("\n========== INTEREST CALCULATION ==========");
        Console.WriteLine("Account Type: " + accountType);
        Console.WriteLine("Interest Rate: " + interestRate + "%");
        Console.WriteLine("Initial Balance: Rs. " + balance);

        for (int year = 1; year <= 5; year++)
        {
            decimal interest = amount * interestRate / 100;
            amount = amount + interest;

            Console.WriteLine("Year " + year + " Balance: Rs. " + amount);
        }

        Console.WriteLine("\nFinal Amount After 5 Years: Rs. " + amount);
        Console.WriteLine("Total Interest Earned: Rs. " + (amount - balance));
    }

    // Transfer Amount
    public void TransferAmount(BankAccount receiver, decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Sender account is inactive.");
        }
        else if (!receiver.isActive)
        {
            Console.WriteLine("Receiver account is inactive.");
        }
        else if (amount <= 0)
        {
            Console.WriteLine("Transfer amount must be positive.");
        }
        else if (amount > MAXIMUM_WITHDRAWAL)
        {
            Console.WriteLine("Maximum transfer limit is Rs. " + MAXIMUM_WITHDRAWAL);
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient balance.");
        }
        else if (balance - amount < MINIMUM_BALANCE)
        {
            Console.WriteLine("Minimum balance of Rs. " + MINIMUM_BALANCE + " must be maintained.");
        }
        else
        {
            balance = balance - amount;
            receiver.balance = receiver.balance + amount;

            totalTransactions++;

            transactions.Add(new Transaction(
                totalTransactions,
                "Transfer Sent",
                amount,
                balance));

            receiver.transactions.Add(new Transaction(
                totalTransactions,
                "Transfer Received",
                amount,
                receiver.balance));

            Console.WriteLine("\nTransfer Successful!");
            Console.WriteLine("Transferred Amount: Rs. " + amount);
            Console.WriteLine("Sender Balance: Rs. " + balance);
            Console.WriteLine("Receiver Balance: Rs. " + receiver.balance);
        }
    }

    // Verify PIN
    public bool VerifyPin()
    {
        int attempts = 0;
        bool verified = false;

        while (attempts < 3)
        {
            Console.Write("Enter your 4-digit PIN: ");
            string enteredPin = Console.ReadLine() ?? "";

            if (enteredPin == accountPin)
            {
                Console.WriteLine("PIN verified successfully!");
                verified = true;
                break;
            }
            else
            {
                attempts++;
                Console.WriteLine("Incorrect PIN. Attempts remaining: " + (3 - attempts));
            }
        }

        if (!verified)
        {
            Console.WriteLine("Account Temporarily Locked.");
        }

        return verified;
    }

    // Process Multiple Deposits
    public void ProcessMultipleDeposits()
    {
        Console.Write("Enter number of deposits: ");
        int count;

        if (!int.TryParse(Console.ReadLine(), out count) || count <= 0)
        {
            Console.WriteLine("Invalid number of deposits.");
            return;
        }

        for (int i = 1; i <= count; i++)
        {
            Console.Write("Enter deposit amount " + i + ": ");
            decimal amount;

            if (!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount. Skipping this deposit.");
                continue;
            }

            Deposit(amount);
        }
    }

    // Ref Parameter
    public static void UpdateBalance(ref decimal balance, decimal amount)
    {
        balance = balance + amount;
        Console.WriteLine("Updated Balance: Rs. " + balance);
    }

    // Value Parameter
    public static decimal CalculateAnnualInterest(decimal balance, decimal rate)
    {
        decimal interest = balance * rate / 100;

        balance = balance + interest;

        Console.WriteLine("Balance inside method: Rs. " + balance);

        return interest;
    }

    // Out Parameters
    public static void CalculateLoanDetails(
        decimal principal,
        decimal rate,
        int years,
        out decimal interest,
        out decimal repayment,
        out decimal monthly)
    {
        interest = principal * rate * years / 100;
        repayment = principal + interest;
        monthly = repayment / (years * 12);

        Console.WriteLine("\n========== LOAN DETAILS ==========");
        Console.WriteLine("Loan Amount: Rs. " + principal);
        Console.WriteLine("Interest: Rs. " + interest);
        Console.WriteLine("Total Repayment: Rs. " + repayment);
        Console.WriteLine("Monthly Payment: Rs. " + monthly);
    }
}

// Transaction Class
class Transaction
{
    public int transactionId;
    public string transactionType = "";
    public decimal transactionAmount;
    public DateTime transactionDate;
    public decimal remainingBalance;

    public Transaction(
        int id,
        string type,
        decimal amount,
        decimal balance)
    {
        transactionId = id;
        transactionType = type;
        transactionAmount = amount;
        transactionDate = DateTime.Now;
        remainingBalance = balance;
    }
}

// Program Class
class Program
{
    static void Main(string[] args)
    {
        Console.Clear();

        Console.WriteLine("==================================");
        Console.WriteLine("     WELCOME TO ABC BANK");
        Console.WriteLine("   BANKING MANAGEMENT SYSTEM");
        Console.WriteLine("==================================");

        BankAccount.DisplayBankName();

        // List to Store Bank Accounts
        List<BankAccount> accounts = new List<BankAccount>();

        // Creating First Account
        Console.WriteLine("\nCREATE FIRST ACCOUNT");

        BankAccount account1 = new BankAccount();
        account1.CreateAccount();

        accounts.Add(account1);

        // Optional Second Account
        BankAccount? account2 = null;
        string anotherAccount;

        do
        {
            Console.Write("\nDo you want to create another account? (Y/N): ");
            anotherAccount = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (anotherAccount == "Y")
            {
                account2 = new BankAccount();
                account2.CreateAccount();

                bool accountExists = accounts.Exists(
                    a => a.accountNumber == account2.accountNumber);

                if (!accountExists)
                {
                    accounts.Add(account2);
                    Console.WriteLine("Second account created successfully!");
                }
                else
                {
                    // Roll Back Rejected Duplicate Account
                    BankAccount.totalAccounts--;
                    BankAccount.totalTransactions--;

                    account2.transactions.Clear();
                    account2 = null;

                    Console.WriteLine("Account number already exists. Please try again.");
                    anotherAccount = "";
                }
            }
            else if (anotherAccount == "N")
            {
                Console.WriteLine("\nProceeding to customer login...");
            }
            else
            {
                Console.WriteLine("Invalid choice! Please enter Y or N.");
            }

        } while (anotherAccount != "Y" && anotherAccount != "N");

        Console.WriteLine("\nTotal Accounts Created: " + BankAccount.totalAccounts);

        // Instance and Static Variable Demonstration
        Console.WriteLine("\n========== OBJECT AND STATIC VARIABLE DEMONSTRATION ==========");

        Console.WriteLine("\nAccount 1 Details:");
        Console.WriteLine("Account Number: " + account1.accountNumber);
        Console.WriteLine("Account Holder: " + account1.accountHolderName);
        Console.WriteLine("Balance: Rs. " + account1.balance);

        if (account2 != null)
        {
            Console.WriteLine("\nAccount 2 Details:");
            Console.WriteLine("Account Number: " + account2.accountNumber);
            Console.WriteLine("Account Holder: " + account2.accountHolderName);
            Console.WriteLine("Balance: Rs. " + account2.balance);
        }
        else
        {
            Console.WriteLine("\nOnly one account was created.");
        }

        // Reference Type Demonstration
        Console.WriteLine("\n========== REFERENCE TYPE DEMONSTRATION ==========");

        BankAccount referenceAccount = account1;

        Console.WriteLine("Account 1 Number: " + account1.accountNumber);
        Console.WriteLine("Reference Account Number: " + referenceAccount.accountNumber);
        Console.WriteLine("Both variables refer to the same BankAccount object.");

        // Shared Static Variables
        Console.WriteLine("\n========== SHARED STATIC VARIABLES ==========");
        Console.WriteLine("Bank Name: " + BankAccount.bankName);
        Console.WriteLine("Total Accounts: " + BankAccount.totalAccounts);
        Console.WriteLine("Total Transactions: " + BankAccount.totalTransactions);

        // Value Parameter Demonstration
        Console.WriteLine("\n========== VALUE PARAMETER DEMONSTRATION ==========");

        decimal originalBalance = 10000;

        Console.WriteLine("Original Balance: Rs. " + originalBalance);

        decimal interestEarned =
            BankAccount.CalculateAnnualInterest(originalBalance, 5);

        Console.WriteLine("Interest Earned: Rs. " + interestEarned);
        Console.WriteLine("Balance After Method Call: Rs. " + originalBalance);

        // Ref Parameter Demonstration
        Console.WriteLine("\n========== REF PARAMETER DEMONSTRATION ==========");

        decimal refBalance = 5000;

        Console.WriteLine("Balance Before Update: Rs. " + refBalance);

        BankAccount.UpdateBalance(ref refBalance, 1000);

        Console.WriteLine("Balance After Update: Rs. " + refBalance);

        // Out Parameter Demonstration
        decimal loanInterest;
        decimal totalRepayment;
        decimal monthlyPayment;

        BankAccount.CalculateLoanDetails(
            50000,
            10,
            2,
            out loanInterest,
            out totalRepayment,
            out monthlyPayment);

        // Customer Login
        Console.WriteLine("\n========== CUSTOMER LOGIN ==========");

        BankAccount? loggedInAccount = null;

        while (loggedInAccount == null)
        {
            Console.Write("Enter Account Number: ");

            if (long.TryParse(Console.ReadLine(), out long loginNumber))
            {
                loggedInAccount = accounts.Find(
                    account => account.accountNumber == loginNumber);
            }

            if (loggedInAccount == null)
            {
                Console.WriteLine("Invalid account number. Please try again.");
            }
        }

        // PIN Verification
        if (loggedInAccount.VerifyPin())
        {
            Console.WriteLine("\nWelcome, " + loggedInAccount.accountHolderName + "!");

            int choice;

            do
            {
                BankAccount.DisplayMenu();

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                    {
                        BankAccount newAccount = new BankAccount();
                        newAccount.CreateAccount();

                        bool accountExists = accounts.Exists(
                            a => a.accountNumber == newAccount.accountNumber);

                        if (!accountExists)
                        {
                            accounts.Add(newAccount);
                            Console.WriteLine("New account added successfully!");
                        }
                        else
                        {
                            // Roll Back Rejected Duplicate Account
                            BankAccount.totalAccounts--;
                            BankAccount.totalTransactions--;

                            newAccount.transactions.Clear();

                            Console.WriteLine("Account number already exists!");
                        }

                        break;
                    }

                    case 2:
                    {
                        Console.WriteLine("\n1. Single Deposit");
                        Console.WriteLine("2. Multiple Deposits");
                        Console.Write("Choose an option: ");

                        if (int.TryParse(Console.ReadLine(), out int depositChoice))
                        {
                            if (depositChoice == 1)
                            {
                                Console.Write("Enter deposit amount: ");

                                if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                                {
                                    loggedInAccount.Deposit(depositAmount);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid amount!");
                                }
                            }
                            else if (depositChoice == 2)
                            {
                                loggedInAccount.ProcessMultipleDeposits();
                            }
                            else
                            {
                                Console.WriteLine("Invalid choice!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input!");
                        }

                        break;
                    }

                    case 3:
                    {
                        Console.Write("Enter withdrawal amount: ");

                        if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                        {
                            loggedInAccount.Withdraw(withdrawAmount);
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount!");
                        }

                        break;
                    }

                    case 4:
                        loggedInAccount.CheckBalance();
                        break;

                    case 5:
                        loggedInAccount.DisplayAccountDetails();
                        break;

                    case 6:
                        loggedInAccount.DisplayTransactions();
                        break;

                    case 7:
                        loggedInAccount.CalculateInterest();
                        break;

                    case 8:
                    {
                        Console.Write("Enter receiver account number: ");

                        if (long.TryParse(Console.ReadLine(), out long receiverNumber))
                        {
                            BankAccount? receiver = accounts.Find(
                                a => a.accountNumber == receiverNumber);

                            if (receiver != null && receiver != loggedInAccount)
                            {
                                Console.Write("Enter transfer amount: ");

                                if (decimal.TryParse(Console.ReadLine(), out decimal transferAmount))
                                {
                                    loggedInAccount.TransferAmount(receiver, transferAmount);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid transfer amount!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Receiver account not found or invalid!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid account number!");
                        }

                        break;
                    }

                    case 9:
                        BankAccount.DisplayBankStatistics();
                        break;

                    case 10:
                        Console.WriteLine("Thank you for banking with ABC Bank!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Please select 1-10.");
                        break;
                }

                // Exit Banking Menu
                if (choice == 10)
                {
                    break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();

            } while (choice != 10);

            Console.WriteLine("\n==================================");
            Console.WriteLine("Thank you for choosing ABC Bank!");
            Console.WriteLine("Have a great day!");
            Console.WriteLine("==================================");

            Console.WriteLine("\nPress any key to close the application...");
            Console.ReadKey();
        }
    }
}
