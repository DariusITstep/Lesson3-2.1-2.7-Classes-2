using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson3_2._1_2._7__Classes_2
{
    internal class Utils
    {
        // IP VALIDATOR
        public static bool isIpAddress(string str)
        {
            if (str == null) return false;
            string[] parts = str.Split('.');
            if (parts.Length != 4) return false;
            foreach (string part in parts)
            {
                if (!int.TryParse(part, out int num)) return false;
                if (num < 0 || num > 255) return false;
            }
            return true;
        }

        // URL VALIDATOR

        public static bool isUrl(string str)
        {
            if (str == null) return false;
            if (!str.StartsWith("http://") && !str.StartsWith("https://")) return false;
            if (str.Length < 8) return false; 
            return true;
        }

        // PATH VALIDATOR

        public static bool isPath(string str)
        {
            if (str == null) return false;
            if (!str.StartsWith("/") && !str.StartsWith("\\")) return false;
            if (str.Length < 2) return false;
            return true;
        }

        // EMAIL VALIDATOR
        public static bool isEmail(string str)
        {
            if (str == null) return false;
            if (!str.Contains("@")) return false;
            if (str.IndexOf('@') == 0 || str.IndexOf('@') == str.Length - 1) return false;
            return true;
        }
    }
}
