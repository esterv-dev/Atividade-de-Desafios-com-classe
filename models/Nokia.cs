using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace classeabstrata.models
{
    public abstract class Nokia : Smartphone
    {
        public override void InstalarApp(string nomeApp)
        {
            Console.WriteLine("Instalando app " + nomeApp + " na PlayStore");
        }
    }
}