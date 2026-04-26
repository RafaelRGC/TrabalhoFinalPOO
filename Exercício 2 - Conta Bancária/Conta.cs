using System;

class ContaBancaria
{
    public int NumeroConta;
    public string NomeTitular;
    public double Saldo;

    public void ReceberDados()
    {
        NumeroConta = int.Parse(Console.ReadLine());
        NomeTitular = Console.ReadLine();
        Saldo = double.Parse(Console.ReadLine());
    }

    public void Depositar(double valor)
    {
        Saldo += valor;
    }

    public void Sacar(double valor)
    {
        if (valor <= Saldo)
            Saldo -= valor;
        else
            Console.WriteLine("Saldo insuficiente!");
    }

    public void Mostrar()
    {
        Console.WriteLine($"{NumeroConta} - {NomeTitular} - {Saldo}");
    }
}