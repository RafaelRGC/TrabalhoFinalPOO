using System;

class Salario
{
    public string Nome;
    public double Base;
    public double Final;

    public void Receber()
    {
        Nome = Console.ReadLine();
        Base = double.Parse(Console.ReadLine());
        Final = Base;
    }

    public void Aumentar(double p)
    {
        Final += Base * p / 100;
    }

    public void Descontar(double p)
    {
        Final -= Base * p / 100;
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Nome} - {Final}");
    }
}