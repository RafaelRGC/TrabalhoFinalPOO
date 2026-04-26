class Program
{
    static void Main()
    {
        Produto p = new Produto();

        p.ReceberDados();
        p.Adicionar(10);
        p.Remover(5);
        p.Mostrar();
    }
}