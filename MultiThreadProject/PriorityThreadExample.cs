using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiThreadProject
{
    class PrintNumbers
    {
        public void numbers()
        {
            for (int i = 0; i <=50; i++)
            {
                Console.WriteLine($"Priority:-{Thread.CurrentThread.Name} Priority:-{Thread.CurrentThread
                    .Name} and value:-{i}");
            }
        }
    }
    internal class PriorityThreadExample
    {
        static void Main(string[] args)
        {
            PrintNumbers p=new PrintNumbers();
            Thread t1 = new Thread(p.numbers);
            Thread t2 = new Thread(p.numbers);

            t1.Name = "Lowest Thread";
            t2.Name = "Highest Thread";

            t1.Priority =ThreadPriority.Lowest;
            t2.Priority =ThreadPriority.Highest;
            t1.Start();
            t2.Start();

        }
    }
}
