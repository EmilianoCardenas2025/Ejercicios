using System;

class Vehiculo
{
    public string Marca;
    public string Modelo;
}

class Auto : Vehiculo
{
    public void Acelerar()
    {
        Console.WriteLine($"El auto {Marca} esta acelerando.");
    }
}

class Program
{
    static void Main()
    {
        Auto a = new Auto();
        a.Marca = "Kia";
        a.Modelo = "Sportage";
        a.Acelerar();
    }
}
