using System;
using System.Collections.Generic;
namespace BankingSystem
{
    public class Client
    {
        protected int id;
        public string name;
        public string details;
        public string address;
        public string contactnumber;
        private readonly List<Issues> issues = new List<Issues>();
        private readonly List<Loan> loans = new List<Loan>();
        private readonly List<Savings> savings = new List<Savings>();
        private BankAdviser adviser;
        public Client(int id, string name, string details, string address, string contactnumber)
        {
            this.id = id; this.name = name; this.details = details;
            this.address = address; this.contactnumber = contactnumber;
        }
        public string Name => name;
        public void AddIssue(Issues issue) => issues.Add(issue);
        public void AddLoan(Loan loan) => loans.Add(loan);
        public Savings OpenSavings(int sid, string sname, string sdetails, string date, int amount)
        {
            var s = new Savings(sid, sname, sdetails, date, amount);
            savings.Add(s);
            return s;
        }
        public void Talks(BankAdviser adviser)
        {
            this.adviser = adviser;
            Console.WriteLine($"{name} talks to {adviser.Name}.");
        }
        public void ProcessRequest()
        {
            Console.WriteLine($"Processing request for {name}.");
        }
        public bool ValidateTransaction()
        {
            bool ok = adviser != null && savings.Count >= 1;
            Console.WriteLine(ok ? "Transaction validated successfully." : "Transaction validation failed.");
            return ok;
        }
    }
}