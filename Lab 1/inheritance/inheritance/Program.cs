using System;

// Base Class
class A
{
    public void ShowA() => Console.WriteLine("Class A Method");
}

// Single + Multilevel Inheritance (A → B → C)
class B : A
{
    public void ShowB() => Console.WriteLine("Class B Method");
}

class C : B   // C inherits A and B
{
    public void ShowC() => Console.WriteLine("Class C Method");
}

// Hierarchical Inheritance (A → D and A → E)
class D : A
{
    public void ShowD() => Console.WriteLine("Class D Method");
}

class E : A
{
    public void ShowE() => Console.WriteLine("Class E Method");
}

class InheritanceDemo
{
    static void Main()
    {
        Console.WriteLine("=== Multilevel Inheritance (A -> B -> C) ===");
        C c = new C();
        c.ShowA();
        c.ShowB();
        c.ShowC();

        Console.WriteLine("\n=== Hierarchical Inheritance (A -> D) ===");
        D d = new D();
        d.ShowA();
        d.ShowD();

        Console.WriteLine("\n=== Hierarchical Inheritance (A-> E) ===");
        E e = new E();
        e.ShowA();
        e.ShowE();
    }
}
