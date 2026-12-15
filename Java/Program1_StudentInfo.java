import java.util.Scanner;

public class Program1_StudentInfo {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.print("Enter Name: ");
        String name = sc.nextLine();
        System.out.print("Enter Branch: ");
        String branch = sc.nextLine();
        System.out.print("Enter Year of Study: ");
        String year = sc.nextLine();
        System.out.print("Enter University: ");
        String university = sc.nextLine();

        System.out.println("\n--- Student Details ---");
        System.out.println("Name: " + name);
        System.out.println("Branch: " + branch);
        System.out.println("Year of Study: " + year);
        System.out.println("University: " + university);

        sc.close();
    }
}
