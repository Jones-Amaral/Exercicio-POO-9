class Veiculo
{
    public virtual void Mover()
    {
        System.Console.WriteLine("Veículo está se movendo.");
    }
}
class Carro : Veiculo
{
    public override void Mover()
    {
        System.Console.WriteLine("O carro está se movendo.");
    }
}
class Bicicleta : Veiculo
{
    public override void Mover()
    {
        System.Console.WriteLine("A bicicleta está sendo pedalada");
    }
}
class Program
{
    static void Main()
    {
        Veiculo v1 = new Veiculo();
        Carro c1 = new Carro();
        Bicicleta b1 = new Bicicleta();
        v1.Mover();
        c1.Mover();
        b1.Mover();
    }
}