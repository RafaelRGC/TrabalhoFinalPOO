using System;

class Filme
{
    public string Nome;
    public string Genero;
    public int Duracao;
    public int Classificacao;

    public Filme(string nome, string genero, int duracao, int classificacao)
    {
        Nome = string.IsNullOrEmpty(nome) ? "Inválido" : nome;
        Genero = genero;
        Duracao = duracao > 0 ? duracao : 0;
        Classificacao = classificacao > 0 ? classificacao : 0;
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Nome} - {Genero} - {Duracao}min - {Classificacao}+");
    }

    public bool PodeAssistir(int idade)
    {
        return idade >= Classificacao;
    }

    public void AlterarDuracao(int nova)
    {
        if (nova > 0)
            Duracao = nova;
    }
}
