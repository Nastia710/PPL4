import java.util.concurrent.Semaphore;

public class Table {
    private final Semaphore[] forks;

    private final Semaphore holdingSlots;

    public Table(int numberOfForks) {
        forks = new Semaphore[numberOfForks];
        for (int i = 0; i < numberOfForks; i++) {
            forks[i] = new Semaphore(1);
        }
        holdingSlots = new Semaphore(numberOfForks - 1);
    }

    public void acquireSlot() {
        try {
            holdingSlots.acquire();
        } catch (InterruptedException e) {
            throw new RuntimeException(e);
        }
    }

    public void releaseSlot() {
        holdingSlots.release();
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