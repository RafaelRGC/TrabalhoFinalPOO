class Program
{
    static void Main()
    {
        ContaBancaria c = new ContaBancaria();

        c.ReceberDados();
        c.Depositar(100);
        c.Sacar(50);
        c.Mostrar();
    }
}
