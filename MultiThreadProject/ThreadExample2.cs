using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiThreadProject
{
    internal class ThreadExample2
    {
        public void Test1()
        {
            Console.WriteLine("Thread Starting");
            for(int i=1;i<10;i++)
            {
                Console.WriteLine("Test1 :-"+i);
            }
            Console.WriteLine("Thread1 Existing");
        }
        public void Test2()
        {
            Console.WriteLine("Thread Starting");
            for (int i = 1; i < 10; i++)
            {
                Console.WriteLine("Test2 :-" + i);
            }
            Console.WriteLine("Thread2 Existing");
        }
        public void Test3()
        {
            Console.WriteLine("Thread Starting");
            for (int i = 1; i < 10; i++)
            {
                Console.WriteLine("Test3:-" + i);
            }
            Console.WriteLine("Thread3 Existing");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Main Thread Starting...");
            ThreadExample2 obj= new ThreadExample2();
            Thread t1 = new Thread(obj.Test1);
            Thread t2 = new Thread(obj.Test2);
            Thread t3 = new Thread(obj.Test3);
            t1.Start();
            t2.Start();
            t3.Start();
            t1.Join();
            t2.Join();
            t3.Join();
            Console.WriteLine("Main Thread Exiting task...");

        }
    }
}
