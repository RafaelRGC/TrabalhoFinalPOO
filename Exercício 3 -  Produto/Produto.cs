using System;

class Produto
{
    public int Codigo;
    public string Nome;
    public double Preco;
    public int Quantidade;

    public void ReceberDados()
    {
        Codigo = int.Parse(Console.ReadLine());
        Nome = Console.ReadLine();
        Preco = double.Parse(Console.ReadLine());
        Quantidade = int.Parse(Console.ReadLine());
    }

    public void Adicionar(int qtd)
    {
        Quantidade += qtd;
    }

    public void Remover(int qtd)
    {
        if (qtd <= Quantidade)
            Quantidade -= qtd;
        else
            Console.WriteLine("Estoque insuficiente!");
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Nome} - {Preco} - Qtd: {Quantidade}");
    }
}