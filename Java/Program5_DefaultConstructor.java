public class Program5_DefaultConstructor {
    int value1, value2;

    Program5_DefaultConstructor() {
        value1 = 10;
        value2 = 20;
        System.out.println("This is a default constructor");
    }

    void display() {
        System.out.println("First value = " + value1);
        System.out.println("Second value = " + value2);
    }

    public static void main(String[] args) {
        Program5_DefaultConstructor obj = new Program5_DefaultConstructor();
        obj.display();
    }
}
