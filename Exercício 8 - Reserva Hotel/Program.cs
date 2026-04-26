class Program
{
    static void Main()
    {
        ReservaHotel r = new ReservaHotel("Rafael", 10, 3, 100);

        r.Mostrar();

        r.AdicionarDiarias(2);
        r.Mostrar();

        r.Cancelar();
        r.Mostrar();

        r.Reativar();
        r.Mostrar();
    }
}