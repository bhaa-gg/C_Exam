using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam.Helpers
{
    internal static class Helper
    {
        public static T ReadInput<T>(string message)
        {
            while (true)
            {
            Console.Write(message);
            string input = Console.ReadLine();

                try
                {
                    T value = (T)Convert.ChangeType(input, typeof(T));
                    return value;
                }
                catch
                {
                    Console.WriteLine($"Invalid input. Please enter a value of type {typeof(T).Name}.");
                }

            }
        }
    }
}
