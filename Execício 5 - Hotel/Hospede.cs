using System;

class Hospede
{
    public string Nome;
    public string Cpf;
    public string Telefone;

    public void Mostrar()
    {
        Console.WriteLine($"{Nome} - {Cpf} - {Telefone}");
    }
}

class Reserva
{
    public int Numero;
    public int Diarias;
    public double Valor;
    public double Total;

    public void Calcular()
    {
        Total = Diarias * Valor;
    }

    public void Mostrar()
    {
        Console.WriteLine($"Reserva {Numero} - Total: {Total}");
    }
}