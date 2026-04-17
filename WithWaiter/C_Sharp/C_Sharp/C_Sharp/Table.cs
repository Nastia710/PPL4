using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp
{
    public class Table
    {
        private readonly Semaphore[] forks;
        private readonly Semaphore waiters;

        public Table(int numberOfForks)
        {
            forks = new Semaphore[numberOfForks];
            for (int i = 0; i < numberOfForks; i++)
            {
                forks[i] = new Semaphore(1, 1);
            }

            waiters = new Semaphore(2, 2);
        }

        public void CallWaiter()
        {
            waiters.WaitOne();
        }

        public void DismissWaiter()
        {
            waiters.Release();
        }

        public void TakeFork(int forkIndex)
        {
            forks[forkIndex].WaitOne();
        }

        public void PutDownFork(int forkIndex)
        {
            forks[forkIndex].Release();
        }
    }
}
