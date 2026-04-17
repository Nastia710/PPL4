import java.util.concurrent.Semaphore;

// WithWaiter

public class Table {
    private final Semaphore[] forks;
    private final Semaphore waiters;

    public Table(int numberOfForks) {
        forks = new Semaphore[numberOfForks];
        for (int i = 0; i < numberOfForks; i++) {
            forks[i] = new Semaphore(1);
        }
        
        waiters = new Semaphore(2); 
    }

    public void callWaiter() {
        try {
            waiters.acquire();
        } catch (InterruptedException e) {
            throw new RuntimeException(e);
        }
    }

    public void dismissWaiter() {
        waiters.release();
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