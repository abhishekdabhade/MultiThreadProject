using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiThreadProject
{
    internal class ThreadExample1
    {
        static void Test1(object max)
        {
           for(int i=0;i<=10;i++)
            {
                Console.WriteLine("Test 1:-"+i);
            }
        }
        static void Test2() 
        {
            for (int i = 0; i <= 10; i++)
            {
                Console.WriteLine("Test 2 is going to sleep");
                Thread.Sleep(7000);

                Console.WriteLine("Test 2:-" + i);
            }
        }
        static void Test3() 
        {
            for (int i = 1; i <=10; i++)
            {
                Console.WriteLine("Test 3:-"+i);
            }
        }
        static void Main(string[] args)
        {
            ThreadStart obj = new ThreadStart(Test2);
            ThreadStart obj1 = new ThreadStart(Test3);
            ParameterizedThreadStart obj2=new ParameterizedThreadStart(Test1);

            Thread t1 =new Thread(obj);
            Thread t2=new Thread(obj1);
            Thread t3 = new Thread(obj2);
            t1.Start();
            t2.Start();
            t3.Start(23);

        }
    }
}
