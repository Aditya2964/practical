import javax.swing.*;
import java.awt.*;
import java.awt.event.ActionEvent;
import java.awt.event.ActionListener;

public class Program12_SimpleCalculator extends JFrame implements ActionListener {
    JTextField t1, t2, result;
    JButton add, sub, mul, div;

    Program12_SimpleCalculator() {
        t1 = new JTextField();
        t2 = new JTextField();
        result = new JTextField();

        add = new JButton("+");
        sub = new JButton("-");
        mul = new JButton("*");
        div = new JButton("/");

        setLayout(new GridLayout(5, 2));
        add(new JLabel("Number 1:"));
        add(t1);
        add(new JLabel("Number 2:"));
        add(t2);
        add(add);
        add(sub);
        add(mul);
        add(div);
        add(new JLabel("Result:"));
        add(result);

        add.addActionListener(this);
        sub.addActionListener(this);
        mul.addActionListener(this);
        div.addActionListener(this);

        setTitle("Simple Calculator");
        setSize(300, 250);
        setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        setVisible(true);
    }

    public void actionPerformed(ActionEvent e) {
        double a = Double.parseDouble(t1.getText());
        double b = Double.parseDouble(t2.getText());
        double ans = 0;

        if (e.getSource() == add) {
            ans = a + b;
        }
        if (e.getSource() == sub) {
            ans = a - b;
        }
        if (e.getSource() == mul) {
            ans = a * b;
        }
        if (e.getSource() == div) {
            ans = a / b;
        }

        result.setText(String.valueOf(ans));
    }

    public static void main(String[] args) {
        new Program12_SimpleCalculator();
    }
}
