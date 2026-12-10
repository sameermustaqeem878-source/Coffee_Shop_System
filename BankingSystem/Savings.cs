using System;
namespace BankingSystem
{
    public class Savings
    {
        protected int id;
        public string name;
        public string details;
        public string date;
        public int amoun;   
        public Savings(int id, string name, string details, string date, int amoun)
        {
            this.id = id; this.name = name; this.details = details;
            this.date = date; this.amoun = amoun;
        }
        public void Add()
        {
            Console.WriteLine($"Savings added: {name}");
            Console.WriteLine($"Amount: {amoun}");
        }
    }
}