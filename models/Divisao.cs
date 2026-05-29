using System;

namespace classeabstrata.models
{
    public class Divisao
    {
        public void Executar()
        {
            Console.WriteLine("Quantas divisões você quer fazer?");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Divisão {i + 1}");
                
                Console.WriteLine("Digite o dividendo:");
                double x = double.Parse(Console.ReadLine());

                Console.WriteLine("Digite o divisor:");
                double y = double.Parse(Console.ReadLine());

                if (y == 0)
                {
                    Console.WriteLine("divisao impossivel");
                }
                else
                {
                    double resultado = x / y;
                    Console.WriteLine("Resultado: " + resultado.ToString("F1"));
                }

                Console.WriteLine("----------------------");
            }
        }
    }
}