using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDetailsbycasting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter student id");
            int sid=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter name");
            string sname=Convert.ToString(Console.ReadLine());
            Console.WriteLine("Enter student fee");
            double sfee=Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Student id is" + sid);
            Console.WriteLine("Student name is  " + sname);
            Console.WriteLine("Student fee is "+sfee);
        }
    }
}
