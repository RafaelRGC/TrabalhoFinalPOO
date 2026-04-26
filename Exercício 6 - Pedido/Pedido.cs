class Pedido
{
    public int Numero;
    public Cliente Cliente;
    public ProdutoPedido Produto;

    public double CalcularTotal()
    {
        return Produto.Subtotal();
    }

    public void Mostrar()
    {
        Console.WriteLine($"Pedido: {Numero}");
        Cliente.Mostrar();
        Console.WriteLine($"Total: {CalcularTotal()}");
    }
}
