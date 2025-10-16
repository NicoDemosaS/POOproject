#nullable enable
using System;
using ProjetoNulidade.Models;
using ProjetoNulidade.Services;

namespace ProjetoNulidade
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Demonstração de Contratos de Nulidade ===\n");

            var userService = new UserService();

            if (userService.TryGetUserByEmail("aluno@utfpr.edu.br", out var person))
            {
                Console.WriteLine($"Usuário encontrado: {person.Name}");

                person.IssuePassport("BR123456");
                Console.WriteLine($"Passaporte emitido: {person.Passport?.Number}");
            }
            else
            {
                Console.WriteLine("Usuário não encontrado.");
            }
        }
    }
}
