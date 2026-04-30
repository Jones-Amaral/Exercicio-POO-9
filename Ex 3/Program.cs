class Funcionario
{
    public virtual void ExibirDados()
    {
        System.Console.WriteLine("Funcionário cadastrado no sistema.");
    }
}
class Gerente : Funcionario
{
    public override void ExibirDados()
    {
        base.ExibirDados();
        System.Console.WriteLine("Gerente também é responsável por liderar a equipe");
    }
}
class Program
{
    static void Main()
    {
        Gerente f = new Gerente();
        f.ExibirDados();
    }
}