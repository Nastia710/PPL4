using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace C_Sharp
{
    public class Philosopher
    {
        private const int Meals = 15;

        private readonly int id;
        private readonly int leftFork;
        private readonly int rightFork;
        private readonly Table table;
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

        /*
         * РІШЕННЯ З ОФІЦІАНТОМ (Токеном):
         * Щоб уникнути дедлоку, філософ спочатку отримує дозвіл від офіціанта.
         * Оскільки офіціант дає лише 2 дозволи одночасно, на столі завжди
         * буде достатньо виделок для цих двох філософів.
         */
        private void PickUpForks()
        {
            table.CallWaiter(); // Кличемо офіціанта (отримуємо токен)

            // Тепер виделки можна брати в однаковому порядку
            table.TakeFork(leftFork);
            table.TakeFork(rightFork);
        }

        private void PutDownForks()
        {
            table.PutDownFork(leftFork);
            table.PutDownFork(rightFork);

            table.DismissWaiter(); // Відпускаємо офіціанта
        }
    }
}
