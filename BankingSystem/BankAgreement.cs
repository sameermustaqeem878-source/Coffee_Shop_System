using System;
namespace BankingSystem
{
    public class BankAgreement
    {
        protected int id;
        public string client;
        public string adviser;
        public string details;
        private readonly Client agreementClient;
        private readonly BankAdviser agreementAdviser;
        public BankAgreement(int id, string details, Client c, BankAdviser a)
        {
            this.id = id;
            this.details = details;
            agreementClient = c;
            agreementAdviser = a;
            client = c.Name;
            adviser = a.Name;
        }
        public void Secure()
        {
            Console.WriteLine("Agreement secured successfully.");
            Console.WriteLine($"Client: {client}");
            Console.WriteLine($"Adviser: {adviser}");
        }
    }
}