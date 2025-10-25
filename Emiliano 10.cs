using System;

class Animal
{
    public virtual void HacerSonido()
    {
        Console.WriteLine("Sonido generico de animal.");
    }
}

class Perro : Animal
{
    public override void HacerSonido()
    {
        Console.WriteLine("Guau");
    }
}

class Gato : Animal
{
    public override void HacerSonido()
    {
        Console.WriteLine("Miau");
    }
}

class Program
{
    static void Main()
    {
        Animal a1 = new Perro();
        Animal a2 = new Gato();

        a1.HacerSonido();
        a2.HacerSonido();
    }
}
