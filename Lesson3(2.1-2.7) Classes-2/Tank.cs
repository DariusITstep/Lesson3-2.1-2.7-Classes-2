using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson3_2._1_2._7__Classes_2
{
    // TASK 7
    internal class Tank
    {
        uint id;
        double maxValue;
        double curValue;
        string cargo;

        static uint count = 0;
        static double totalMaxVal = 0.0;
        static double totalCurVal = 0.0;
        public uint Id
        {
            get => id;           
        }
        public double MaxValue
        {
            get => maxValue;
            set => maxValue = (value < 1000 | value > 5000) ? 1000 : value;
        }
        public double CurValue
        {
            get => curValue;
            set => curValue = (value < 0.0 || value > maxValue) ? curValue : value;
        }

        public string Cargo
        {
            get => cargo;
            set => cargo = (value == "Gas" || value == "Dizel" || value == "Oil") ? value : "None";
        }

        public static uint Count { get => count; }

        public static double TotalMaxVal { get => totalMaxVal; }

        public static double TotalCurVal { get => totalCurVal; }

        public Tank() : this(1000, 0.0, "None") {}

        public Tank(double maxVal) : this(maxVal, 0.0, "None") {}

        public Tank(double maxVal, string cargo) : this(maxVal, 0.0, cargo) {}        

        public Tank(double maxVal, double curVal, string cargo)
        {
            id = ++count;

            MaxValue = maxVal;
            CurValue = curVal;
            Cargo = cargo;

            totalMaxVal += maxVal;
            totalCurVal += curVal;
        }

        public void print()
        {
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Max value: {MaxValue}");
            Console.WriteLine($"Current value: {CurValue}");
            Console.WriteLine($"Type cargo: {Cargo}");
        }        
    }    
}
