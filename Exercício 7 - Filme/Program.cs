class Program
{
    static void Main()
    {
        Filme f = new Filme("Velozes", "Ação", 120, 16);

        f.Mostrar();

        if (f.PodeAssistir(15))
            Console.WriteLine("Pode assistir");
        else
            Console.WriteLine("Não pode assistir");

        f.AlterarDuracao(140);
        f.Mostrar();
    }
}