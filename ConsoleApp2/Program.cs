using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        //Q-1, Write a C# program that creates two threads. One thread should print numbers from 1 to 10 with a delay of 200 milliseconds between each number,
        //while the other thread should print letters from A to J with a delay of 300 milliseconds between each letter. Ensure that both threads run concurrently and complete their execution.
        /*
                static void Main(string[] args)
                    {
                        Thread threadA = new Thread(PrintNumbers);
                        Thread threadB = new Thread(PrintLetters);

                        threadA.Start();
                        threadB.Start();

                        threadA.Join();
                        threadB.Join();
                    }

                    static void PrintNumbers()
                    {
                        for (int i = 1; i <= 10; i++)
                        {
                            Console.WriteLine("ThreadA is running: "+ i);
                            Thread.Sleep(200);
                        }
                    }

                    static void PrintLetters()
                    {
                        for (char c = 'A'; c <= 'J'; c++)
                        {
                            Console.WriteLine("ThreadA is running: "+c);
                            Thread.Sleep(300);
                        }
                    }*/
        //Q-2, Write a C# program that demonstrates the use of a Mutex to synchronize access to a shared resource between two threads.
        
        static int counter = 0;
        static int counter1 = 0;
        static readonly object locker = new object();

        static void Main()
        {
            Thread t1 = new Thread(Increment);
            Thread t2 = new Thread(Increment);
            Thread t3 = new Thread(Increment1);
            Thread t4 = new Thread(Increment1);

            t1.Start();
            t2.Start();
            t1.Join();
            t2.Join();

            t3.Start();
            t4.Start();
            t3.Join();
            t4.Join();

            Console.WriteLine("Final Counter (Without Lock): " + counter);
            Console.WriteLine("Final Counter (With Lock): " + counter1);
        }
        static void Increment()
        {
            for (int i = 0; i < 100000; i++)
            {
              counter++;
            }
        }
        static void Increment1()
        {
            for (int i = 0; i < 100000; i++)
            {
                lock (locker)
                {
                    counter1++;
                }
            }
        }
        }
    }