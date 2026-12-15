class Animal {
    void sound() {
        System.out.println("Animal makes a sound");
    }

    void eat() {
        System.out.println("Animal eats food");
    }
}

class Dog extends Animal {
    @Override
    void sound() {
        System.out.println("Dog barks");
    }

    @Override
    void eat() {
        System.out.println("Dog eats bones");
    }
}

public class Program8_MethodOverriding {
    public static void main(String[] args) {
        Dog obj = new Dog();
        obj.sound();
        obj.eat();
    }
}
