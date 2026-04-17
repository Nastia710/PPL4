public class Philosopher extends Thread {
    private static final int Meals = 15;

    private final int id;
    private final int leftFork;
    private final int rightFork;
    private final Table table;

    public Philosopher(int id, Table table) {
        this.id = id;
        this.table = table;
        this.leftFork = id;
        this.rightFork = (id + 1) % 5;
    }

    @Override
    public void run() {
        for (int meal = 1; meal <= Meals; meal++) {
            think(meal);
            pickUpForks();
            eat(meal);
            putDownForks();
        }
        System.out.printf("Філософ %d завершив усі %d прийоми їжі.%n", id, Meals);
    }

    private void think(int meal) {
        System.out.printf("Філософ %d розмірковує      [ітерація %d/%d]%n", id, meal, Meals);
    }

    private void eat(int meal) {
        System.out.printf("Філософ %d їсть             [ітерація %d/%d]%n", id, meal, Meals);
    }

    private void pickUpForks() {
        if (id == 0) {
            table.takeFork(leftFork);  
            table.takeFork(rightFork);
        } else {
            table.takeFork(rightFork);
            table.takeFork(leftFork);
        }
    }

    private void putDownForks() {
        table.putDownFork(leftFork);
        table.putDownFork(rightFork);
    }
}