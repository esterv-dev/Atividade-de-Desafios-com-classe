using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace classeabstrata.models
{
    public class Notas
    {
        public double A { get; set; }
         public double B { get; set; }
          public double C{ get; set; }

          public void Media()
        {
            Console.WriteLine("Insira a nota A");
            A = double.Parse(Console.ReadLine());
             Console.WriteLine("Insira a nota B");
            B = double.Parse(Console.ReadLine());
             Console.WriteLine("Insira a nota C");
            C = double.Parse(Console.ReadLine());
            
            double soma = A+B+C;
            double resultado = soma/3;
            Console.WriteLine("A média é " + resultado.ToString("F1"));
        }

    }
}