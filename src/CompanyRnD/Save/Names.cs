using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace CompanyRnD
{
    internal static class Names
    {
        static readonly System.Random rng = new System.Random();
        const string Vowels = "AEIOU";

        /// <summary>Three letters (at least one vowel and one consonant; Y is a consonant), a dash, three digits.</summary>
        public static string Random()
        {
            while (true)
            {
                var letters = new string(Enumerable.Range(0, 3).Select(_ => (char)('A' + rng.Next(26))).ToArray());
                bool vowel = letters.Any(c => Vowels.IndexOf(c) >= 0), consonant = letters.Any(c => Vowels.IndexOf(c) < 0);
                if (vowel && consonant) return $"{letters}-{rng.Next(1000):000}";
            }
        }

        /// <summary>Letters, numbers, spaces and punctuation; up to 36 characters.</summary>
        public static string Clean(string s)
        {
            var c = new string((s ?? "").Where(ch => ch < 128 && (char.IsLetterOrDigit(ch) || char.IsPunctuation(ch) || ch == ' ')).ToArray()).Trim();
            return c.Length > 36 ? c.Substring(0, 36) : c;
        }
    }
}
