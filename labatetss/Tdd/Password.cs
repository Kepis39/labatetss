using System;
using System.Collections.Generic;
using System.Text;

namespace TDD
{
    public class Password
    {
        private const string Letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Digits = "0123456789";

        public string Value { get; set; } = string.Empty;

        public bool IsValid()
        {
            if (string.IsNullOrEmpty(Value))
            {
                return false;
            }

            if (Value.Length < 6 || Value.Length > 10)
            {
                return false;
            }

            int digitCount = Value.Count(char.IsDigit);
            return digitCount >= 2;
        }

        public string Generate()
        {
            int length = Random.Shared.Next(6, 11);
            int digitCount = Random.Shared.Next(2, length + 1);
            char[] chars = new char[length];

            for (int i = 0; i < digitCount; i++)
            {
                chars[i] = Digits[Random.Shared.Next(Digits.Length)];
            }

            string allChars = Letters + Digits;
            for (int i = digitCount; i < length; i++)
            {
                chars[i] = allChars[Random.Shared.Next(allChars.Length)];
            }

            for (int i = chars.Length - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }

            Value = new string(chars);
            return Value;
        }
    }
}
