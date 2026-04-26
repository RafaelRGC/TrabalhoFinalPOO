using System;

class ReservaHotel
{
    public string Nome;
    public int Quarto;
    public int Diarias;
    public double Valor;
    public string Status;

    public ReservaHotel(string nome, int quarto)
    {
        Nome = string.IsNullOrEmpty(nome) ? "Hóspede não informado" : nome;
        Quarto = quarto > 0 ? quarto : 1;
        Diarias = 1;
        Valor = 50;
        Status = "Ativa";
    }

    public ReservaHotel(string nome, int quarto, int diarias, double valor)
    {
        Nome = string.IsNullOrEmpty(nome) ? "Hóspede não informado" : nome;
        Quarto = quarto > 0 ? quarto : 1;
        Diarias = diarias > 0 ? diarias : 1;
        Valor = valor > 0 ? valor : 50;
        Status = "Ativa";
    }

    public double Total()
    {
        return Diarias * Valor;
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Nome} - Quarto {Quarto} - {Diarias} dias - {Status} - Total: {Total()}");
    }

    public void AdicionarDiarias(int qtd)
    {
        if (qtd > 0)
            Diarias += qtd;
    }

    public void Cancelar()
    {
        Status = "Cancelada";
    }

    public void Reativar()
    {
        Status = "Ativa";
    }
}