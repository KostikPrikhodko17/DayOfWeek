using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        enum DayOfWeek // enum == перечисления
        {
            Mondey = 1,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }
        static void Main(string[] argg)
        {
            DayOfWeek dayOfWeek;

            Console.Write("Введите день недели(числом 1-7):\t");

            int value = int.Parse(Console.ReadLine());

            if (Enum.IsDefined(typeof(DayOfWeek), value))
            {
                dayOfWeek = (DayOfWeek)value;
            }
            else
            {
                throw new Exception("Invalid DayOfWeek value. ");
            }
            Console.WriteLine(dayOfWeek);
        }
    }
}