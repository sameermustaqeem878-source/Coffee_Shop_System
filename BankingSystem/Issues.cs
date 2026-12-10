using System;
namespace BankingSystem
{
    public class Issues
    {
        protected int id;
        public string detals;
        public Issues(int id, string detals)
        {
            this.id = id;
            this.detals = detals;
        }
        public void Acommodate()
        {
            Console.WriteLine($"Issue accommodated: {detals}.");
        }
    }
}