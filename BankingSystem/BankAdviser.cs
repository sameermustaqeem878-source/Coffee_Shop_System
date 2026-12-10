using System;
namespace BankingSystem{
    public class BankAdviser{
        protected int id;
        public string name;
        public string status;
        public string position;
        public string credentials;
        private string username;
        private string password;
        public BankAdviser(int id, string name, string status, string position,
                           string credentials, string username, string password)
        {
            this.id = id; this.name = name; this.status = status;
            this.position = position; this.credentials = credentials;
            this.username = username; this.password = password;
        }
        public string Name => name;
        public void Add(){
            Console.WriteLine($"Adviser {name} added.");
        }
        public bool Verification(string user, string pass)
        {
            bool ok = user == username && pass == password;
            if (ok) Console.WriteLine("Adviser verified successfully.");
            else Console.WriteLine("Adviser verification failed.");
            return ok;
        }
    }
}