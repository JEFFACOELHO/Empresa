using System;
using Empresa;

class program
{
    static void Main()
    {
    
    Vendedor vendedor = new Vendedor(); // Criando uma instância da classe Vendedor
        vendedor.Nome = "João silva"; // Atribuindo o nome do vendedor

     Gerente gerente = new Gerente(); // Criando uma instância da classe Gerente
        gerente.Nome = "Maria Oliveira"; // Atribuindo o nome do gerente


        Console.WriteLine($"Vendedor: {vendedor.Nome}, Comissão: {vendedor.comissao()}"); // Exibindo o nome e a comissão do vendedor
        Console.WriteLine($"Gerente: {gerente.Nome}, Comissão: {gerente.comissao()}"); // Exibindo o nome e a comissão do gerente
    }

}