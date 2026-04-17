// WithWaiter

public class Main {
    public static void main(String[] args) {
        
        int numberOfPhilosophers = 5;
        Table table = new Table(numberOfPhilosophers);
        Philosopher[] philosophers = new Philosopher[numberOfPhilosophers];

        for (int i = 0; i < numberOfPhilosophers; i++) {
            philosophers[i] = new Philosopher(i, table);
        }

        for (int i = 0; i < numberOfPhilosophers; i++) {
            philosophers[i].start();
        }
    }
}