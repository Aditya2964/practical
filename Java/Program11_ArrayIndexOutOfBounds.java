public class Program11_ArrayIndexOutOfBounds {
    public static void main(String[] args) {
        try {
            int[] a = {1, 2, 3, 4, 5};
            System.out.println("value is:" + a[6]);
        } catch (Exception e) {
            System.out.println(e);
        } finally {
            System.out.println("finally block Guaranteed to execute");
        }
    }
}
