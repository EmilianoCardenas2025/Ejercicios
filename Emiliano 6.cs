using System;

class Calculadora
{
    public int Sumar(int a, int b) => a + b;

    public double Sumar(double a, double b) => a + b;

    public int Sumar(int a, int b, int c) => a + b + c;
}

class Program
{
    static void Main()
    {
        Calculadora calc = new Calculadora();
        Console.WriteLine(calc.Sumar(2, 5));
        Console.WriteLine(calc.Sumar(3.5, 3.8));
        Console.WriteLine(calc.Sumar(1, 2, 3));
    }
}
