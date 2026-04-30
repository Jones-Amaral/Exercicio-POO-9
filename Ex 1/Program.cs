class Matematica
{
    public int Multiplicar(int n1, int n2)
    {
        return n1 * n2;
    }
    public int Multiplicar(int n1, int n2, int n3)
    {
        return n1 * n2 * n3;
    }
    public double Multiplicar(double n1, double n2)
    {
        return n1 * n2;
    }

}
class Program
{
    static void Main()
    {
        Matematica calc = new Matematica();

        System.Console.WriteLine(calc.Multiplicar(4, 5));
        System.Console.WriteLine(calc.Multiplicar(4, 5, 6));
        System.Console.WriteLine(calc.Multiplicar(4.0, 5.0));
    }
}