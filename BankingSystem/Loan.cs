using System;
namespace BankingSystem
{
    public class Loan
    {
        protected int id;
        public string name;
        public string details;
        public int amount;
        public string date;
        public string duedate;
        public Loan(int id, string name, string details, int amount, string date, string duedate)
        {
            this.id = id; this.name = name; this.details = details;
            this.amount = amount; this.date = date; this.duedate = duedate;
        }
        public void Add()
        {
            Console.WriteLine($"Loan added: {name}");
            Console.WriteLine($"Amount: {amount}");
        }
        public void Update(int newAmount, string newDueDate)
        {
            amount = newAmount;
            duedate = newDueDate;
            Console.WriteLine("Loan updated successfully.");
        }
    }
}