using System;
namespace BankingSystem
{
    public class Accounts
    {
        public int id;
        public string type;
        public string details;
        private readonly Client client;
        public Accounts(int id, string type, string details,
                        int cid, string cname, string cdetails, string caddr, string cphone)
        {
            this.id = id; this.type = type; this.details = details;
            client = new Client(cid, cname, cdetails, caddr, cphone);
        }
        public Client Client => client;
        public void Verify()
        {
            Console.WriteLine($"Account verified for {client.Name}.");
        }
    }
}