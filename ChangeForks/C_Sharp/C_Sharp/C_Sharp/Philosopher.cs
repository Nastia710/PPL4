using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp
{
    public class Philosopher
    {
        private const int Meals = 15;

        private int id;
        private int leftFork;
        private int rightFork;
        private Table table;
        public Thread Thread;

        public Philosopher(int id, Table table)
        {
            this.id = id;
            this.table = table;
            this.leftFork = id;
            this.rightFork = (id + 1) % 5;
            Thread = new Thread(Run);
        }

        private void Run()
        {
            for (int meal = 1; meal <= Meals; meal++)
            {
                Think(meal);
                PickUpForks();
                Eat(meal);
                PutDownForks();
            }
            Console.WriteLine($"Філософ {id} завершив усі {Meals} прийоми їжі.");
        }

        private void Think(int meal)
        {
            Console.WriteLine($"Філософ {id} розмірковує      [ітерація {meal}/{Meals}]");
        }

        private void Eat(int meal)
        {
            Console.WriteLine($"Філософ {id} їсть             [ітерація {meal}/{Meals}]");
        }

        private void PickUpForks()
        {
            if (id == 0)
            {
                table.TakeFork(leftFork); 
                table.TakeFork(rightFork);
            }
            else
            {
                table.TakeFork(rightFork);
                table.TakeFork(leftFork);
            }
        }

        private void PutDownForks()
        {
            table.PutDownFork(leftFork);
            table.PutDownFork(rightFork);
        }
    }
}
