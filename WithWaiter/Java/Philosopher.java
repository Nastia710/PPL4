public class Philosopher extends Thread {
    private static final int MEALS = 15;

    private final int philosopherId;
    private final int leftForkIndex;
    private final int rightForkIndex;
    private final Table table;

    public Philosopher(int id, Table table) {
        this.philosopherId = id;
        this.table = table;
        this.leftForkIndex = id;
        this.rightForkIndex = (id + 1) % 5;
    }

    @Override
    public void run() {
        for (int meal = 1; meal <= MEALS; meal++) {
            think(meal);
            pickUpForks();
            eat(meal);
            putDownForks();
        }
        System.out.printf("Філософ %d успішно завершив трапезу (%d разів).%n", philosopherId, MEALS);
    }

    private void think(int meal) {
        System.out.printf("Філософ %d розмірковує (ітерація %d/%d)%n", philosopherId, meal, MEALS);
    }

    private void eat(int meal) {
        System.out.printf("Філософ %d смачно їсть  (ітерація %d/%d)%n", philosopherId, meal, MEALS);
    }

    private void pickUpForks() {
        table.callWaiter();
        
        table.takeFork(leftForkIndex);
        table.takeFork(rightForkIndex);
    }

    private void putDownForks() {
        table.putDownFork(leftForkIndex);
        table.putDownFork(rightForkIndex);
        
        table.dismissWaiter();
    }
}