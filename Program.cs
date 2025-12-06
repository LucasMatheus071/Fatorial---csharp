
using System;
using System.Numerics;

namespace Fatorial
{
    class Program
    {
        static void Main(string[] args)
        {
            string opcao = "s";

            while (opcao == "s")
            {
                BigInteger valor = LerNumero();

                try
                {
                    BigInteger resultado = Fatorial(valor);
                    Console.WriteLine($"O fatorial de {valor} é igual à {resultado:N0}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"erro: {ex.Message}");
                }
                opcao = LerOpcao();
            }
            Console.WriteLine("Encerrando o programa. Obrigado por usar o calculo de fatorial!");
        }
        static string LerOpcao()
        {
            while (true)
            {
                
                Console.WriteLine("Você quer calcular outro Fatorial? (s/n)");
                
                string? entrada = Console.ReadLine()?.ToLower();
                
                if(entrada == "s" || entrada == "n")
                    return entrada;
                
                Console.WriteLine("Digite 's' para sim e 'n' para não");
            }
            
            
        }
        
        static BigInteger LerNumero()
        {
            while (true)
            {
                Console.WriteLine("De que número você quer calcular o Fatorial?");
                string? entrada = Console.ReadLine();

                if (BigInteger.TryParse(entrada, out BigInteger valor))
                    return valor;

                Console.WriteLine("Entrada inválida! Tente novamente.\n");
            }
        }


        public static BigInteger Fatorial(BigInteger x)
        {
            if (x < 0)
                throw new ArgumentException("Fatorial não existe para números negativos");

            return x == 1 || x == 0 ? 1 : x * Fatorial(x - 1);
        }
    }
}