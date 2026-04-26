class Program
{
    static void Main()
    {
        Cliente c = new Cliente();
        c.Nome = "Rafael";
        c.Cpf = "123";
        c.Cidade = "Araxá";

        ProdutoPedido p = new ProdutoPedido();
        p.Descricao = "Notebook";
        p.Preco = 3000;
        p.Quantidade = 2;

        Pedido ped = new Pedido();
        ped.Numero = 1;
        ped.Cliente = c;
        ped.Produto = p;

        ped.Mostrar();
    }
}
