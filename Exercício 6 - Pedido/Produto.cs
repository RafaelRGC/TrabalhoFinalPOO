class ProdutoPedido
{
    public string Descricao;
    public double Preco;
    public int Quantidade;

    public double Subtotal()
    {
        return Preco * Quantidade;
    }
}