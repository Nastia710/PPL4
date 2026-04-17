using System.Threading;

namespace C_Sharp
{
    public class Table
    {
        private readonly Semaphore[] forks;
        private readonly Semaphore holdingSlots;

        public Table(int numberOfForks)
        {
            forks = new Semaphore[numberOfForks];
            for (int i = 0; i < numberOfForks; i++)
            {
                forks[i] = new Semaphore(1, 1);
            }
            holdingSlots = new Semaphore(numberOfForks - 1, numberOfForks - 1);
        }

        public void AcquireSlot()
        {
            holdingSlots.WaitOne();
        }

        public void ReleaseSlot()
        {
            holdingSlots.Release();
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