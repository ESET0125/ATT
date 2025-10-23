using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogiTrack
{
    internal class user
    {
        public int userID;
        public string username;
        public string password;
        public string email;
        public string firstName;
        public string lastName;
        public int age;
        public string phone_number;
        public string city;

        public  user() { }

        public user(string username, string password)
        {
            this.username = username;
            this.password = password;
        }
        public bool IsRegistrationDataValid()
        {
            if (string.IsNullOrEmpty(this.username) ||
                string.IsNullOrEmpty(this.password) ||
                string.IsNullOrEmpty(this.firstName) ||
                string.IsNullOrEmpty(this.email) ||
                string.IsNullOrEmpty(this.city))
            {
                Console.WriteLine("Error: Missing required field (Username, Password, Name, Email, or City).");
                return false;
            }

            if (this.age <= 0)
            {
                Console.WriteLine("Error: Age must be a positive number.");
                return false;
            }

            return true;
        }
    }
}
