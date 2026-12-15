public class Program5_ParameterizedConstructor {
    int c;

    Program5_ParameterizedConstructor(int a, int b) {
        c = a + b;
        System.out.println("This is a parameterized constructor");
    }

    void display() {
        System.out.println("Addition = " + c);
    }

    public static void main(String[] args) {
        Program5_ParameterizedConstructor obj = new Program5_ParameterizedConstructor(10, 20);
        obj.display();
    }
}
