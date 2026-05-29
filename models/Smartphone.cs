using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Threading.Tasks;

namespace classeabstrata.models
{
    public abstract class Smartphone
    {
        public string Modelo { get; set; }
        public int Numero { get; set; }
        public int IMEI { get; set; }
        public int Memoria { get; set; }

        public virtual void Ligar(int numero)
        {
            Console.WriteLine("Ligando para: " + numero + "...");
        }

        public virtual void ReceberLigacao()
        {
            Random rand = new Random();
            int ddd = rand.Next(11, 100);

            // 2. Gera os primeiros 4 dígitos após o 9 (entre 1000 e 9999)
            int parte1 = rand.Next(1000, 10000);

            // 3. Gera os últimos 4 dígitos (entre 0 e 9999) com formatação
            int parte2 = rand.Next(0, 10000);

            // 4. Monta a string formatada: (XX) 9XXXX-XXXX
            string telefone = $"({ddd}) 9{parte1}-{parte2:D4}";

            Console.WriteLine("Recebendo ligação de " + telefone);
        }

        public abstract void InstalarApp(string nomeApp);
    }
}
