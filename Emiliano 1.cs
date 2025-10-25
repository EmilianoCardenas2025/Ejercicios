using System;

class Persona
{
    public string Nombre;
    public int Edad;
    public string Ciudad;

    public void Saludar()
    {
        Console.WriteLine($"Hola, mi nombre es {Nombre} y tengo {Edad} años.");
    }
}

// Ejemplo de uso
class Program
{
    static void Main()
    {
        Persona p1 = new Persona();
        p1.Nombre = "Emiliano";
        p1.Edad = 28;
        p1.Ciudad = "Manta";
        p1.Saludar();
    }
}
