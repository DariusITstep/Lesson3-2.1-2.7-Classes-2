using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Lesson3_2._1_2._7__Classes_2
{
    // TASK 4
    internal class WebSite
    {
        string name;
        string path;
        string ipAddress;
        string info;

        public string Name
        {
            get => name;
            set => name = (value == null || value == "" || value.Length > 20) ? "Unnamed" : value; 
        }

        public string Path
        {
            get => path;
            set => path = Utils.isPath(value) ? value : "/..."; 
        }

        public string IpAddress
        {
            get => ipAddress;
            set => ipAddress = Utils.isIpAddress(value) ? value : "0.0.0.0."; 
        }

        public string Info
        {
            get => info;
            set => info = (value == null || value == "" || value.Length > 100) ? "No info" : value;            
        }

        public WebSite() : this("Unname", "/...", "0.0.0.0.", "No info") {}

        public WebSite(string name) : this(name, "/...", "0.0.0.0.", "No info") {}

        public WebSite(string name, string path, string ip, string info)
        {
            Name = name;
            Path = path;
            IpAddress = ip;
            Info = info;
        }

        public void print()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Path: {Path}");
            Console.WriteLine($"IP: {IpAddress}");
            Console.WriteLine($"Info: {Info}");
        }
    }
}



