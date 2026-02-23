using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiThreadProject
{
    internal class ThreadExample4
    {
        class BankAccount
        {
            public int balance = 12000;
            public object lockobject=new object();
            public void withdrawalamt(int amount)
            {
                lock (lockobject)
                {
                    Console.WriteLine($"{Thread.CurrentThread.Name} is withdrawing amount: {amount}");
                    if (amount <= balance)
                    {
                        this.balance = balance - amount;
                        //Thread.sleep(1000);
                        Console.WriteLine($"{Thread.CurrentThread.Name} current balance: {this.balance}");
                    }
                    else
                    {
                        Console.WriteLine("Insufficient Balance");
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            BankAccount bankAccount=new BankAccount();
            Thread t1 = new Thread(() =>bankAccount.withdrawalamt(4000));
            Thread t2 = new Thread(() =>bankAccount.withdrawalamt(3000));
            t1.Name = "Abhi";
            t2.Name = "Rahul";
            t1.Start();
            t2.Start();


        }
    }
}
