class Program
{
    static void Main()
    {
        Salario s = new Salario();

        s.Receber();
        s.Aumentar(10);
        s.Descontar(5);
        s.Mostrar();
    }
}