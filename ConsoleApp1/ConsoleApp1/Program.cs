using ConsoleApp1.Model;

String Name;
decimal SalcdoIncial = 0;

Console.Write("Digite seu nome: ");
Name = Console.ReadLine();

try
{
    

    ContaBancaria conta1 = new ContaBancaria(Name, SalcdoIncial);

    conta1.ConsultarSaldo();
    conta1.Depositar(10000);

}
catch (Exception ex)
{

	Console.WriteLine(ex.ToString());
}

