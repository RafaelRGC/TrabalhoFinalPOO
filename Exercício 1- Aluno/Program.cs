class Program
{
    static void Main()
    {
        Aluno a = new Aluno();

        a.ReceberDados();
        a.CalcularMedia();
        a.CalcularNotaFinal();
        a.Imprimir();
    }
}