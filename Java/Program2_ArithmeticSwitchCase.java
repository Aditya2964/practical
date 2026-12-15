import java.util.Scanner;

public class Program2_ArithmeticSwitchCase {
    public static void main(String[] args) {
        Scanner s = new Scanner(System.in);
        System.out.print("Enter two numbers: ");
        int a = s.nextInt();
        int b = s.nextInt();

        while (true) {
            System.out.print("\n1.Add 2.Subtract 3.Multiply 4.Divide 5.Exit\nChoice: ");
            int ch = s.nextInt();
            switch (ch) {
                case 1:
                    System.out.println(a + b);
                    break;
                case 2:
                    System.out.println(a - b);
                    break;
                case 3:
                    System.out.println(a * b);
                    break;
                case 4:
                    System.out.println(b != 0 ? a / b : "Cannot divide by zero");
                    break;
                case 5:
                    return;
                default:
                    System.out.println("Invalid Choice");
            }
        }
    }
}
