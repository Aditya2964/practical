public class Program6_MethodOverloading {
    void add(int a, int b) {
        System.out.println("Sum of two integers: " + (a + b));
    }

    void add(int a, int b, int c) {
        System.out.println("Sum of three integers: " + (a + b + c));
    }

    void add(double a, double b) {
        System.out.println("Sum of two doubles: " + (a + b));
    }

    public static void main(String[] args) {
        Program6_MethodOverloading obj = new Program6_MethodOverloading();
        obj.add(10, 20);
        obj.add(10, 20, 30);
        obj.add(5.5, 4.5);
    }
}
