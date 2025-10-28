/* Assignment 10.2.3
3. Write a program in C# Sharp to find a string that starts and ends with a specific character.
Test Data :
The cities are : 'ROME','LONDON','NAIROBI','CALIFORNIA','ZURICH','NEW DELHI','AMSTERDAM','ABU DHABI','PARIS'
Input starting character for the string : A
Input ending character for the string : M
Expected Output :
The city starting with A and ending with M is : AMSTERDAM
*/

namespace Assignment_10._2._3
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Program
    {
        public static void Main(string[] args)
        {
            List<string> cities = new List<string>
            {
                "ROME", "LONDON", "NAIROBI", "CALIFORNIA", "ZURICH",
                "NEW DELHI", "AMSTERDAM", "ABU DHABI", "PARIS"
            };

            char startChar = 'A';
            char endChar = 'M';

            var result = cities.FirstOrDefault(city => city.StartsWith(startChar) && city.EndsWith(endChar));

            if (result != null)
            {
                Console.WriteLine($"The city starting with {startChar} and ending with {endChar} is : {result}");
            }
            else
            {
                Console.WriteLine($"No city found starting with {startChar} and ending with {endChar}.");
            }
        }
    }
}