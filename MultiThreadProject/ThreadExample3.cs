using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiThreadProject
{
    class Counter
    {
        public int count = 10;
        public object lockobject=new object();
        public void IncreaseCount()
        {
            lock (lockobject )
            {
                Console.WriteLine($"Thread {Thread.CurrentThread.Name} working on this method");
                count++;
                Console.WriteLine("Count Valie:-"+count);
                Console.WriteLine($"Thread {Thread.CurrentThread.Name} finishing work");
            }
        }
    }
    internal class ThreadExample3
    {
        static void Main(string[] args)
        {
            Counter c=new Counter();
            Thread t1 = new Thread(c.IncreaseCount);
            Thread t2 = new Thread(c.IncreaseCount);
            Thread t3 = new Thread(c.IncreaseCount);
            t1.Name = "T1";
            t2.Name = "T2";
            t3.Name = "T3";
            t1.Start();
            t2.Start();
            t3.Start();
            Console.WriteLine("Count Value:-"+c.count);

        }
    }
}
