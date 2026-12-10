using System;
namespace BankingSystem{
    public class Program{
        public static void Main(){
            Console.WriteLine("===== BANKING SYSTEM =====\n");
            var account = new Accounts(1, "Current", "Primary account",
                                       100, "Sameer", "Regular client", "Karachi", "0300-1234567");
            Client client = account.Client;
            Console.WriteLine("[Accounts]");
            account.Verify();
            var adviser = new BankAdviser(7, "Javeria", "Active", "Senior Adviser",
                                          "MBA Finance", "javeria", "pass123");
            Console.WriteLine("\n[Bank Adviser]");
            adviser.Add();
            adviser.Verification("javeria", "pass123");
            Console.WriteLine("\n[Client - Talks]");
            client.Talks(adviser);
            Console.WriteLine("\n[Client Operations]");
            client.ProcessRequest();
            Savings savings = client.OpenSavings(20, "Monthly Savings", "Monthly saving", "2026-03-01", 10000);
            client.ValidateTransaction();
            Console.WriteLine("\n[Issues]");
            var issue = new Issues(1, "Card Problem");
            client.AddIssue(issue);
            issue.Acommodate();
            Console.WriteLine("\n[Loan]");
            var loan = new Loan(10, "Personal Loan", "Personal loan", 50000, "2026-01-01", "2027-01-01");
            client.AddLoan(loan);
            loan.Add();
            loan.Update(55000, "2027-06-01");
            Console.WriteLine("\n[Savings]");
            savings.Add();
            Console.WriteLine("\n[Bank Agreement]");
            var agreement = new BankAgreement(500, "Loan agreement", client, adviser);
            agreement.Secure();
            Console.WriteLine("\n===== PROGRAM COMPLETED =====");
        }
    }}