using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson3_2._1_2._7__Classes_2
{
    // TASK 5
    internal class Magazine
    {
        string name;
        int age;
        string info;
        int phone;
        string email;

        public string Name
        {
            get => name;
            set => name = (value == null || value == "" || value.Length > 20) ? "Unnamed" : value; 
        }
        public int Age
        {
            get => age;
            set => age = value < 0 || value > 1000 ? value : 0;
        }
        public string Info
        {
            get => info;
            set => info = (value == null || value == "" || value.Length > 100) ? "No info" : value;
        }
        public int Phone
        {
            get => phone;
            set => phone = value.ToString().Length != 10 ? 0 : value;
        }
        public string Email
        {
            get => email;
            set => email = (Utils.isEmail(value) || value != null) ? value : "No email";
        }

        public Magazine() : this("Unname", 0, "No info", 0, "No email") {}
        public Magazine(string name) : this(name, 0, "No info", 0, "No email") {}
        public Magazine(string name, int age, string info, int phone, string email)
        {
            Name = name;
            Age = age;  
            Info = info;
            Phone = phone;
            Email = email;
        }

        public void print()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Info: {Info}");
            Console.WriteLine($"Phone: {Phone}");
            Console.WriteLine($"Email: {Email}");
        }
    }
}
