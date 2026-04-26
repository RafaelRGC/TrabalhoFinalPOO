class Cliente
{
    public string Nome;
    public string Cpf;
    public string Cidade;

    public void Mostrar()
    {
        Console.WriteLine($"{Nome} - {Cpf} - {Cidade}");
    }
}
