class Program
{
    static void Main()
    {
        Hospede h = new Hospede();
        h.Nome = "Rafael";
        h.Cpf = "123";
        h.Telefone = "999";

        Reserva r = new Reserva();
        r.Numero = 1;
        r.Diarias = 3;
        r.Valor = 100;

        r.Calcular();

        h.Mostrar();
        r.Mostrar();
    }
}