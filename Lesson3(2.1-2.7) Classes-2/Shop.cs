using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Lesson3_2._1_2._7__Classes_2
{
    // TASK 6
    internal class Shop
    {
        string name;
        string profile;
        int phone;
        string email;

        public string Name
        {
            get => name;
            set => name = (value == null || value == "" || value.Length > 30) ? "Unname" : value;
        }

        public string Profile
        {
            get => profile;
            set => profile = (value == null || value == "" || value.Length > 50) ? "No profile" : value;
        }
        public int Phone
        {
            get => phone;
            set => phone = (value.ToString().Length != 10) ? 0 : value;
        }
        public string Email
        {
            get => email;
            set => email = (value == null || value == "" ||!Utils.isEmail(value)) ? "No email" : value;
        }

        public Shop() : this("Unname", "No profile", 0, "No email") {}
        public Shop(string name) : this(name, "No profile", 0, "No email") {}
        public Shop(string name, string profile, int phone, string email)
        {
            Name = name;
            Profile = profile;
            Phone = phone;
            Email = email;            
        }
        public void print()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Profile: {Profile}");
            Console.WriteLine($"Phone: {Phone}");
            Console.WriteLine($"Email: {Email}");
        }
    }
}
