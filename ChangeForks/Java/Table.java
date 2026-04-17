import java.util.concurrent.Semaphore;

public class Table {
    private Semaphore[] forks;

    public Table(int numberOfForks) {
        forks = new Semaphore[numberOfForks];
        for (int i = 0; i < numberOfForks; i++) {
            forks[i] = new Semaphore(1);
        }
    }

    public void takeFork(int forkIndex) {
        try {
            forks[forkIndex].acquire();
        } catch (InterruptedException e) {
            throw new RuntimeException(e);
        }
    }

    public void putDownFork(int forkIndex) {
        forks[forkIndex].release();
    }
}