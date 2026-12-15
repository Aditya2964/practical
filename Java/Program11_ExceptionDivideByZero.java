public class Program11_ExceptionDivideByZero {
    public static void main(String[] args) {
        try {
            int data = 100 / 0; // show divide by zero exception
        } catch (Exception e) {
            System.out.println(e + " divide by zero Exception");
        }
    }
}
