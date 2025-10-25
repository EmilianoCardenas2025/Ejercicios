using System;

class Rectangulo
{
    public double Base;
    public double Altura;

    public double CalcularArea()
    {
        return Base * Altura;
    }

    public double CalcularPerimetro()
    {
        return 2 * (Base + Altura);
    }

    public void MostrarDatos()
    {
        Console.WriteLine($"Area: {CalcularArea()}");
        Console.WriteLine($"Perimetro: {CalcularPerimetro()}");
    }
}

class Program
{
    static void Main()
    {
        Rectangulo r = new Rectangulo();
        r.Base = 3;
        r.Altura = 6;
        r.MostrarDatos();
    }
}
