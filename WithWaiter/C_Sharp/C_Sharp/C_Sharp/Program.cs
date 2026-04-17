using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp
{
    //WithWaiter
    public class Program
    {
        static void Main(string[] args)
        {
            int numberOfPhilosophers = 5;
            Table table = new Table(numberOfPhilosophers);
            Philosopher[] philosophers = new Philosopher[numberOfPhilosophers];

            for (int i = 0; i < numberOfPhilosophers; i++)
            {
                philosophers[i] = new Philosopher(i, table);
            }

            for (int i = 0; i < numberOfPhilosophers; i++)
            {
                philosophers[i].Thread.Start();
            }
        }
    }
}
