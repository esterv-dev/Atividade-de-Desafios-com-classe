using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace classeabstrata.models
{
    public abstract class Iphone : Smartphone
    {
        public override void InstalarApp(string nomeApp)
        {
            Console.WriteLine("Instalando o app  " + nomeApp + " na App Store");
        }
    }
}